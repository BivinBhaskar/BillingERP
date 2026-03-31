using BillingERP.DL.Data;
using BillingERP.DL.Entities;
using BillingERP.Lib.Dtos;
using Microsoft.EntityFrameworkCore;

namespace BillingERP.BL.Services
{
    public class ReportService : IReportService
    {
        private readonly BillingContext _db;

        // Default account codes used here - change to match your COA or replace with a mapping table
        private const string CODE_AR = "1200";     // Accounts Receivable
        private const string CODE_SALES = "4000";  // Sales / Income
        private const string CODE_CASH = "1000";   // Cash
        private const string CODE_BANK = "1010";   // Bank
        private const string CODE_AP = "2000";     // Accounts Payable
        private const string CODE_EXPENSE = "5100";// Expense

        public ReportService(BillingContext db)
        {
            _db = db;
        }

        #region Helpers
        private Task<Account?> GetAccountByCodeAsync(string code)
            => _db.Accounts.FirstOrDefaultAsync(a => a.AccountCode == code && a.IsActive);

        private Task<VoucherType?> GetVoucherTypeByCodeAsync(string code)
            => _db.VoucherTypes.FirstOrDefaultAsync(v => v.Code == code);
        #endregion

        #region PostExpense
        public async Task<(bool Success, string? Message)> PostExpenseAsync(ExpenseDto dto)
        {
            if (dto == null) return (false, "Expense dto is null.");

            // Idempotency check
            if (await _db.Vouchers.AnyAsync(v => v.SourceModule == "Expense" && v.SourceID == dto.ExpenseID))
                return (false, "Expense already posted.");

            // NOTE: DbSet name assumed to be Expenses (plural). Change if your context uses different name.
            var exp = await _db.Expense.FirstOrDefaultAsync(x => x.ExpenseID == dto.ExpenseID);
            if (exp == null) return (false, "Expense not found.");

            // Get accounts
            var expenseAccount = await GetAccountByCodeAsync(CODE_EXPENSE);
            var cashAccount = await GetAccountByCodeAsync(CODE_CASH);
            var bankAccount = await GetAccountByCodeAsync(CODE_BANK);
            var apAccount = await GetAccountByCodeAsync(CODE_AP);

            if (expenseAccount == null) return (false, $"Expense account {CODE_EXPENSE} not found.");
            if (apAccount == null) return (false, $"AP account {CODE_AP} not found.");
            if (cashAccount == null) return (false, $"Cash account {CODE_CASH} not found.");
            // bankAccount optional

            var vt = await GetVoucherTypeByCodeAsync("EXP");
            if (vt == null) return (false, "VoucherType EXP not configured.");

            var voucher = new Voucher
            {
                VoucherTypeID = vt.VoucherTypeID,
                VoucherNo = $"EXP-{DateTime.UtcNow:yyyyMMddHHmmss}-{exp.ExpenseID}",
                VoucherDate = exp.Date,
                ReferenceNo = exp.ExpenseID.ToString(),
                Narration = exp.Description,
                SourceModule = "Expense",
                SourceID = exp.ExpenseID,
        
            };

            var je = new JournalEntry
            {
                JournalDate = exp.Date,
                Narration = exp.Description,
   
            };

            var lines = new List<JournalLine>();

            // Debit Expense
            lines.Add(new JournalLine
            {
                Debit = exp.Amount,
                Credit = 0m,
                AccountID = expenseAccount.AccountID,
                Narration = exp.Description,
                PostingDate = exp.Date,
            });

            // Credit: if Paid -> Cash/Bank, else -> AP
            var isPaid = !string.IsNullOrEmpty(exp.PaymentStatus) && exp.PaymentStatus.ToLower().Contains("paid");
            if (isPaid)
            {
                var paidAcc = (!string.IsNullOrEmpty(exp.PaymentType) && exp.PaymentType.ToLower().Contains("bank")) ? bankAccount : cashAccount;
                if (paidAcc == null) return (false, "Paid account (cash/bank) not configured.");

                lines.Add(new JournalLine
                {
                    Debit = 0m,
                    Credit = exp.Amount,
                    AccountID = paidAcc.AccountID,
                    Narration = $"Paid for Expense #{exp.ExpenseID}",
                    PostingDate = exp.Date,
                    PartyType = "Vendor",
                    PartyID = exp.VendorID
                });
            }
            else
            {
                lines.Add(new JournalLine
                {
                    Debit = 0m,
                    Credit = exp.Amount,
                    AccountID = apAccount.AccountID,
                    Narration = $"Payable to vendor {exp.VendorID}",
                    PostingDate = exp.Date,
                    PartyType = "Vendor",
                    PartyID = exp.VendorID
                });
            }

            // Persist in transaction
            await using var tx = await _db.Database.BeginTransactionAsync();
            try
            {
                await _db.Vouchers.AddAsync(voucher);
                await _db.SaveChangesAsync();

                je.VoucherID = voucher.VoucherID;
                await _db.JournalEntries.AddAsync(je);
                await _db.SaveChangesAsync();

                foreach (var l in lines) l.JournalID = je.JournalID;
                await _db.JournalLines.AddRangeAsync(lines);
                await _db.SaveChangesAsync();

                // check balanced
                var totals = await _db.JournalLines.Where(j => j.JournalID == je.JournalID)
                    .GroupBy(j => j.JournalID)
                    .Select(g => new { D = g.Sum(x => x.Debit), C = g.Sum(x => x.Credit) })
                    .FirstAsync();

                if (totals.D != totals.C) throw new InvalidOperationException("Journal not balanced.");

                voucher.IsPosted = true;
                voucher.PostedAt = DateTime.UtcNow;
                _db.Vouchers.Update(voucher);
                await _db.SaveChangesAsync();

                await tx.CommitAsync();
                return (true, null);
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                return (false, ex.Message);
            }
        }
        #endregion

        #region PostInvoice
        public async Task<(bool Success, string? Message)> PostInvoiceAsync(InvoiceDto dto)
        {
            if (dto == null) return (false, "Invoice dto is null.");

            // Prevent double-posting
            if (await _db.Vouchers.AnyAsync(v => v.SourceModule == "Invoice" && v.SourceID == dto.InvoiceID))
                return (false, "Invoice already posted.");

            // NOTE: DbSet name assumed to be Invoices (plural)
            var inv = await _db.Invoices.FirstOrDefaultAsync(i => i.InvoiceID == dto.InvoiceID);
            if (inv == null) return (false, "Invoice not found.");

            var arAccount = await GetAccountByCodeAsync(CODE_AR);
            var salesAccount = await GetAccountByCodeAsync(CODE_SALES);
            var cashAccount = await GetAccountByCodeAsync(CODE_CASH);
            var bankAccount = await GetAccountByCodeAsync(CODE_BANK);

            if (arAccount == null) return (false, $"AR account {CODE_AR} not found.");
            if (salesAccount == null) return (false, $"Sales account {CODE_SALES} not found.");

            var vt = await GetVoucherTypeByCodeAsync("SALES");
            if (vt == null) return (false, "VoucherType SALES not configured.");

            var voucher = new Voucher
            {
                VoucherTypeID = vt.VoucherTypeID,
                VoucherNo = $"INV-{DateTime.UtcNow:yyyyMMddHHmmss}-{inv.InvoiceID}",
                VoucherDate = inv.InvoiceDate,
                ReferenceNo = inv.InvoiceNo,
                Narration = $"Invoice #{inv.InvoiceNo}",
                SourceModule = "Invoice",
                SourceID = inv.InvoiceID,
     
            };

            var je = new JournalEntry
            {
                JournalDate = inv.InvoiceDate,
                Narration = $"Invoice #{inv.InvoiceNo}",
    
            };

            var lines = new List<JournalLine>();

            // Debit Accounts Receivable (full invoice grand total)
            lines.Add(new JournalLine
            {
                AccountID = arAccount.AccountID,
                Debit = inv.GrandTotal,
                Credit = 0m,
                Narration = $"Invoice {inv.InvoiceNo} - AR",
                PostingDate = inv.InvoiceDate,
                PartyType = "Customer",
       
            });

            // Credit Sales
            lines.Add(new JournalLine
            {
                AccountID = salesAccount.AccountID,
                Debit = 0m,
                Credit = inv.GrandTotal,
                Narration = $"Invoice {inv.InvoiceNo} - Sales",
                PostingDate = inv.InvoiceDate
            });

            // Persist
            await using var tx = await _db.Database.BeginTransactionAsync();
            try
            {
                await _db.Vouchers.AddAsync(voucher);
                await _db.SaveChangesAsync();

                je.VoucherID = voucher.VoucherID;
                await _db.JournalEntries.AddAsync(je);
                await _db.SaveChangesAsync();

                foreach (var l in lines) l.JournalID = je.JournalID;
                await _db.JournalLines.AddRangeAsync(lines);
                await _db.SaveChangesAsync();

                var totals = await _db.JournalLines.Where(j => j.JournalID == je.JournalID)
                    .GroupBy(j => j.JournalID)
                    .Select(g => new { D = g.Sum(x => x.Debit), C = g.Sum(x => x.Credit) })
                    .FirstAsync();

                if (totals.D != totals.C) throw new InvalidOperationException("Journal not balanced.");

                voucher.IsPosted = true;
                voucher.PostedAt = DateTime.UtcNow;
                _db.Vouchers.Update(voucher);
                await _db.SaveChangesAsync();

                await tx.CommitAsync();
                return (true, null);
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                return (false, ex.Message);
            }
        }
        #endregion

        #region PostPayment
        public async Task<(bool Success, string? Message)> PostPaymentAsync(PaymentDto dto)
        {
            if (dto == null) return (false, "Payment dto is null.");

            // Prevent double-posting
            if (await _db.Vouchers.AnyAsync(v => v.SourceModule == "Payment" && v.SourceID == dto.PaymentID))
                return (false, "Payment already posted.");

            var pay = await _db.Payment.FindAsync(dto.PaymentID); // DbSet assumed to be Payments
            if (pay == null) return (false, "Payment not found.");

            // Determine if customer payment or supplier payment by your flag
            var isCustomerPayment = pay.IsCustomerPayment; // field in your Payment entity
            var cashAccount = await GetAccountByCodeAsync(CODE_CASH);
            var bankAccount = await GetAccountByCodeAsync(CODE_BANK);
            var arAccount = await GetAccountByCodeAsync(CODE_AR);
            var apAccount = await GetAccountByCodeAsync(CODE_AP);

            if (cashAccount == null) return (false, $"Cash account {CODE_CASH} not found.");
            if (arAccount == null || apAccount == null) return (false, "AR/AP accounts missing.");

            var vt = await GetVoucherTypeByCodeAsync("RCPT"); // receipts/payments
            if (vt == null) return (false, "VoucherType RCPT missing.");

            var voucher = new Voucher
            {
                VoucherTypeID = vt.VoucherTypeID,
                VoucherNo = $"PAY-{DateTime.UtcNow:yyyyMMddHHmmss}-{pay.PaymentID}",
                VoucherDate = pay.PaymentDate,
                ReferenceNo = pay.ReferenceNo,
                Narration = pay.Notes,
                SourceModule = "Payment",
                SourceID = pay.PaymentID,
                CreatedBy = pay.CreatedBy
            };

            var je = new JournalEntry
            {
                JournalDate = pay.PaymentDate,
                Narration = pay.Notes,
                CreatedBy = pay.CreatedBy
            };

            var lines = new List<JournalLine>();

            // Determine paid account (cash vs bank) from PaymentMode or PaymentType
            var paidAccount = (!string.IsNullOrEmpty(pay.PaymentMode) && pay.PaymentMode.ToLower().Contains("bank")) ? bankAccount : cashAccount;
            if (paidAccount == null) return (false, "Paid account (cash/bank) not configured.");

            if (isCustomerPayment)
            {
                // Customer paid: Debit Cash/Bank, Credit AR
                lines.Add(new JournalLine
                {
                    AccountID = paidAccount.AccountID,
                    Debit = pay.Amount,
                    Credit = 0m,
                    Narration = $"Payment received (Customer) #{pay.PaymentID}",
                    PostingDate = pay.PaymentDate,
                    PartyType = "Customer",
                    PartyID = pay.CustomerID
                });

                lines.Add(new JournalLine
                {
                    AccountID = arAccount.AccountID,
                    Debit = 0m,
                    Credit = pay.Amount,
                    Narration = $"Reduce AR for Payment #{pay.PaymentID}",
                    PostingDate = pay.PaymentDate,
                    PartyType = "Customer",
                    PartyID = pay.CustomerID
                });
            }
            else
            {
                // Supplier payment: Debit AP, Credit Cash/Bank
                lines.Add(new JournalLine
                {
                    AccountID = apAccount.AccountID,
                    Debit = pay.Amount,
                    Credit = 0m,
                    Narration = $"Reduce AP for Payment #{pay.PaymentID}",
                    PostingDate = pay.PaymentDate,
                    PartyType = "Supplier",
                    PartyID = pay.SupplierID
                });

                lines.Add(new JournalLine
                {
                    AccountID = paidAccount.AccountID,
                    Debit = 0m,
                    Credit = pay.Amount,
                    Narration = $"Payment to Supplier #{pay.PaymentID}",
                    PostingDate = pay.PaymentDate,
                    PartyType = "Supplier",
                    PartyID = pay.SupplierID
                });
            }

            // Persist
            await using var tx = await _db.Database.BeginTransactionAsync();
            try
            {
                await _db.Vouchers.AddAsync(voucher);
                await _db.SaveChangesAsync();

                je.VoucherID = voucher.VoucherID;
                await _db.JournalEntries.AddAsync(je);
                await _db.SaveChangesAsync();

                foreach (var l in lines) l.JournalID = je.JournalID;
                await _db.JournalLines.AddRangeAsync(lines);
                await _db.SaveChangesAsync();

                var totals = await _db.JournalLines.Where(j => j.JournalID == je.JournalID)
                    .GroupBy(j => j.JournalID)
                    .Select(g => new { D = g.Sum(x => x.Debit), C = g.Sum(x => x.Credit) })
                    .FirstAsync();

                if (totals.D != totals.C) throw new InvalidOperationException("Journal not balanced.");

                voucher.IsPosted = true;
                voucher.PostedAt = DateTime.UtcNow;
                _db.Vouchers.Update(voucher);
                await _db.SaveChangesAsync();

                await tx.CommitAsync();
                return (true, null);
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                return (false, ex.Message);
            }
        }
        #endregion

        #region Reports
        public async Task<List<AccountDto>> TrialBalanceAsync(DateTime? asOf = null)
        {
            // journal lines optionally filtered by asOf
            var lines = _db.JournalLines.AsQueryable();
            if (asOf.HasValue)
            {
                var end = asOf.Value.Date;
                lines = lines.Where(l => l.PostingDate <= end);
            }

            // group by account metadata so we can compute totals even when there are no lines
            var q = from a in _db.Accounts
                    join jl in lines on a.AccountID equals jl.AccountID into gj
                    from jl in gj.DefaultIfEmpty()
                    group jl by new
                    {
                        a.AccountID,
                        a.AccountCode,
                        a.Name,
                        a.AccountType,
                        a.NormalBalance,
                        a.AccountGroupID,
                        a.IsBankAccount,
                        a.IsActive,
                    } into g
                    select new AccountDto
                    {
                        AccountID = g.Key.AccountID,
                        AccountCode = g.Key.AccountCode,
                        Name = g.Key.Name,
                        AccountType = g.Key.AccountType,
                        NormalBalance = g.Key.NormalBalance,
                        IsBankAccount = g.Key.IsBankAccount,
                        IsActive = g.Key.IsActive,

                        // aggregates: null-check since grouped value (jl) can be null
                        TotalDebit = g.Sum(x => x != null ? x.Debit : 0m),
                        TotalCredit = g.Sum(x => x != null ? x.Credit : 0m),

                        // Convention: Balance = Debit - Credit (you can flip sign if you prefer NormalBalance handling)
                        Balance = g.Sum(x => x != null ? x.Debit : 0m) - g.Sum(x => x != null ? x.Credit : 0m)
                    };

            var list = await q.OrderBy(r => r.AccountCode).ToListAsync();
            return list;
        }

        public async Task<List<JournalLineDto>> DayBookAsync(DateTime from, DateTime to)
        {
            // normalize bounds to dates
            var startDate = from.Date;
            var endDate = to.Date;

            var q = from jl in _db.JournalLines
                    join a in _db.Accounts on jl.AccountID equals a.AccountID
                    join je in _db.JournalEntries on jl.JournalID equals je.JournalID into jeg
                    from je in jeg.DefaultIfEmpty()
                    join v in _db.Vouchers on je.VoucherID equals v.VoucherID into vg
                    from v in vg.DefaultIfEmpty()
                    where jl.PostingDate >= startDate && jl.PostingDate <= endDate
                    orderby jl.PostingDate, v.VoucherNo
                    select new JournalLineDto
                    {
                        JournalLineID = jl.JournalLineID,
                        JournalID = jl.JournalID,
                        AccountID = jl.AccountID,
                        Debit = jl.Debit,
                        Credit = jl.Credit,
                        Narration = jl.Narration,
                        PostingDate = jl.PostingDate,

                        // account info
                        AccountName = a.Name,   // your JournalLineDto has AccountName property - ensure it exists
                        AccountCode = a.AccountCode,

                        // voucher info (may be null)
                        VoucherNo = v != null ? v.VoucherNo : null,
                        SourceModule = v != null ? v.SourceModule : null,

                        // party / cost center if present in your model
                        PartyType = jl.PartyType,
                        PartyID = jl.PartyID,
                        CostCenter = jl.CostCenter
                    };

            return await q.ToListAsync();
        }
        public async Task<List<JournalLineDto>> LedgerAsync(int accountId, DateTime? from = null, DateTime? to = null)
        {
            var q = from jl in _db.JournalLines
                    join je in _db.JournalEntries on jl.JournalID equals je.JournalID into jeg
                    from je in jeg.DefaultIfEmpty()
                    join v in _db.Vouchers on je.VoucherID equals v.VoucherID into vg
                    from v in vg.DefaultIfEmpty()
                    where jl.AccountID == accountId
                    select new
                    {
                        jl.JournalLineID,
                        jl.JournalID,
                        jl.AccountID,
                        jl.Debit,
                        jl.Credit,
                        jl.Narration,
                        jl.PostingDate,
                        je.JournalDate,
                        v.VoucherNo,
                        v.SourceModule,
                        jl.PartyType,
                        jl.PartyID,
                        jl.CostCenter
                    };

            if (from.HasValue) q = q.Where(x => x.PostingDate >= from.Value.Date);
            if (to.HasValue) q = q.Where(x => x.PostingDate <= to.Value.Date);

            var raw = await q.OrderBy(x => x.PostingDate).ThenBy(x => x.JournalLineID).ToListAsync();

            // Get account meta for code/name
            var accountMeta = await _db.Accounts
                                       .Where(a => a.AccountID == accountId)
                                       .Select(a => new { a.AccountCode, a.Name })
                                       .FirstOrDefaultAsync();

            // Map to DTOs
            var result = raw.Select(r => new JournalLineDto
            {
                JournalLineID = r.JournalLineID,
                JournalID = r.JournalID,
                AccountID = r.AccountID,
                AccountCode = accountMeta?.AccountCode ?? string.Empty,
                AccountName = accountMeta?.Name ?? string.Empty,
                Debit = r.Debit,
                Credit = r.Credit,
                Narration = r.Narration,
                PostingDate = r.PostingDate,
                VoucherNo = r.VoucherNo,
                SourceModule = r.SourceModule,
                PartyType = r.PartyType,
                PartyID = r.PartyID,
                CostCenter = r.CostCenter
            }).ToList();

            return result;
        }
        #endregion
    }
}

