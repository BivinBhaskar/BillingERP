//using AutoMapper;
//using BillingERP.DL.Data;
//using BillingERP.DL.Entities;
//using Microsoft.EntityFrameworkCore;

//namespace BillingERP.BL.Services
//{
//    public class AccountingPostingService : IAccountingPostingService
//    {
//        private readonly BillingContext _db;

//        public AccountingPostingService(BillingContext db)
//        {
//            _db = db;
//        }

//        public async Task PostExpenseAsync(long expenseId, string postedBy)
//        {
//            using var tx = await _db.Database.BeginTransactionAsync();

//            try
//            {
//                var expense = await _db.Expense
//                    .AsNoTracking()
//                    .FirstOrDefaultAsync(e => e.ExpenseID == expenseId);

//                if (expense == null)
//                    throw new Exception("Expense not found");

//                bool alreadyPosted = await _db.Vouchers.AnyAsync(v =>
//                    v.SourceModule == "EXPENSE" &&
//                    v.SourceID == expenseId);

//                if (alreadyPosted)
//                    return;

//                var voucherTypeId = await _db.VoucherTypes
//                    .Where(v => v.Code == "EXP")
//                    .Select(v => v.VoucherTypeID)
//                    .FirstAsync();

//                var expenseAccount = await _db.Accounts
//                    .FirstAsync(a => a.AccountCode == "5100"); // Expense

//                var cashAccount = await _db.Accounts
//                    .FirstAsync(a => a.AccountCode == "1000"); // Cash

//                var voucher = new Voucher
//                {
//                    VoucherTypeID = voucherTypeId,
//                    VoucherNo = $"EXP-{DateTime.UtcNow:yyyyMMddHHmmss}-{expenseId}",
//                    VoucherDate = expense.Date,
//                    SourceModule = "EXPENSE",
//                    SourceID = expenseId,
//                    Narration = expense.Description,
//                    IsPosted = false
//                };

//                _db.Vouchers.Add(voucher);
//                await _db.SaveChangesAsync();

//                var journal = new JournalEntry
//                {
//                    VoucherID = voucher.VoucherID,
//                    JournalDate = expense.Date,
//                    Narration = expense.Description,
//                    CreatedBy = postedBy
//                };

//                _db.JournalEntries.Add(journal);
//                await _db.SaveChangesAsync();

//                var lines = new[]
//                {
//                new JournalLine
//                {
//                    JournalID = journal.JournalID,
//                    AccountID = expenseAccount.AccountID,
//                    Debit = expense.Amount,
//                    Credit = 0,
//                    PostingDate = expense.Date,
//                    Narration = expense.Description
//                },
//                new JournalLine
//                {
//                    JournalID = journal.JournalID,
//                    AccountID = cashAccount.AccountID,
//                    Debit = 0,
//                    Credit = expense.Amount,
//                    PostingDate = expense.Date,
//                    Narration = expense.Description
//                }
//            };

//                if (lines.Sum(l => l.Debit) != lines.Sum(l => l.Credit))
//                    throw new Exception("Journal is not balanced");

//                _db.JournalLines.AddRange(lines);

//                voucher.IsPosted = true;
//                voucher.PostedAt = DateTime.UtcNow;

//                await _db.SaveChangesAsync();
//                await tx.CommitAsync();
//            }
//            catch
//            {
//                await tx.RollbackAsync();
//                throw;
//            }
//        }
//    }
//}
using BillingERP.DL.Data;
using BillingERP.DL.Entities;
using Microsoft.EntityFrameworkCore;
using Polly;

namespace BillingERP.BL.Services
{
    public class AccountingPostingService : IAccountingPostingService
    {
        private readonly BillingContext _db;

        public AccountingPostingService(BillingContext db)
        {
            _db = db;
        }

        public async Task PostExpenseAsync(long expenseId, string postedBy)
        {
            var strategy = _db.Database.CreateExecutionStrategy();

            await strategy.ExecuteAsync(async () =>
            {
                using var tx = await _db.Database.BeginTransactionAsync();

                try
                {
                    var expense = await _db.Expense
                        .FirstOrDefaultAsync(e => e.ExpenseID == expenseId);

                    if (expense == null)
                        throw new Exception("Expense not found");

                    if (expense.IsPostedToAccounts)
                        return;

                    bool alreadyPosted = await _db.Vouchers.AnyAsync(v =>
                        v.SourceModule == "EXPENSE" &&
                        v.SourceID == expenseId);

                    if (alreadyPosted)
                        return;

                    var voucherTypeId = await _db.VoucherTypes
                        .Where(v => v.Code == "EXP")
                        .Select(v => v.VoucherTypeID)
                        .FirstAsync();

                    var expenseAccount = await _db.Accounts
                        .FirstAsync(a => a.AccountCode == "5100");

                    var cashAccount = await _db.Accounts
                        .FirstAsync(a => a.AccountCode == "1000");

                    var voucher = new Voucher
                    {
                        VoucherTypeID = voucherTypeId,
                        VoucherNo = $"EXP-{DateTime.UtcNow:yyyyMMddHHmmss}-{expenseId}",
                        VoucherDate = expense.Date,
                        SourceModule = "EXPENSE",
                        SourceID = expenseId,
                        Narration = expense.Description,
                        IsPosted = false
                    };

                    _db.Vouchers.Add(voucher);
                    await _db.SaveChangesAsync();

                    var journal = new JournalEntry
                    {
                        VoucherID = voucher.VoucherID,
                        JournalDate = expense.Date,
                        Narration = expense.Description,
                        CreatedBy = postedBy
                    };

                    _db.JournalEntries.Add(journal);
                    await _db.SaveChangesAsync();

                    var lines = new[]
                    {
                new JournalLine
                {
                    JournalID = journal.JournalID,
                    AccountID = expenseAccount.AccountID,
                    Debit = expense.Amount,
                    Credit = 0,
                    PostingDate = expense.Date,
                    Narration = expense.Description
                },
                new JournalLine
                {
                    JournalID = journal.JournalID,
                    AccountID = cashAccount.AccountID,
                    Debit = 0,
                    Credit = expense.Amount,
                    PostingDate = expense.Date,
                    Narration = expense.Description
                }
            };

                    if (lines.Sum(l => l.Debit) != lines.Sum(l => l.Credit))
                        throw new Exception("Journal is not balanced");

                    _db.JournalLines.AddRange(lines);

                    expense.IsPostedToAccounts = true;
                    _db.Expense.Update(expense);

                    voucher.IsPosted = true;
                    voucher.PostedAt = DateTime.UtcNow;

                    await _db.SaveChangesAsync();
                    await tx.CommitAsync();
                }
                catch
                {
                    await tx.RollbackAsync();
                    throw;
                }
            });
        }

        public async Task PostPaymentAsync(long paymentId, string postedBy)
        {
            var strategy = _db.Database.CreateExecutionStrategy();

            await strategy.ExecuteAsync(async () =>
            {
                using var tx = await _db.Database.BeginTransactionAsync();

                try
                {
                    var payment = await _db.Payment
                        .FirstOrDefaultAsync(p => p.PaymentID == paymentId);

                    if (payment == null)
                        throw new Exception("Payment not found");

                    if (payment.IsPostedToAccounts)
                        return;

                    // Prevent duplicate posting
                    bool alreadyPosted = await _db.Vouchers.AnyAsync(v =>
                        v.SourceModule == "PAYMENT" &&
                        v.SourceID == paymentId);

                    if (alreadyPosted)
                        return;

                    // Voucher Type
                    var voucherTypeId = await _db.VoucherTypes
                        .Where(v => v.Code == "RCPT")
                        .Select(v => v.VoucherTypeID)
                        .FirstAsync();

                    // Accounts
                    var cashAccount = await _db.Accounts
                        .FirstAsync(a => a.AccountCode == "1000");

                    var customerAccount = await _db.Accounts
                        .FirstAsync(a => a.AccountCode == "1200"); // Customer Receivable

                    // Voucher
                    var voucher = new Voucher
                    {
                        VoucherTypeID = voucherTypeId,
                        VoucherNo = $"PAY-{DateTime.UtcNow:yyyyMMddHHmmss}-{paymentId}",
                        VoucherDate = payment.PaymentDate,
                        SourceModule = "PAYMENT",
                        SourceID = paymentId,
                        Narration = $"Customer Payment Received",
                        IsPosted = false
                    };

                    _db.Vouchers.Add(voucher);
                    await _db.SaveChangesAsync();

                    // Journal Entry
                    var journal = new JournalEntry
                    {
                        VoucherID = voucher.VoucherID,
                        JournalDate = payment.PaymentDate,
                        Narration = voucher.Narration,
                        CreatedBy = postedBy
                    };

                    _db.JournalEntries.Add(journal);
                    await _db.SaveChangesAsync();

                    // Journal Lines
                    var lines = new[]
                    {
                new JournalLine
                {
                    JournalID = journal.JournalID,
                    AccountID = cashAccount.AccountID,
                    Debit = payment.Amount,
                    Credit = 0,
                    PostingDate = payment.PaymentDate,
                    Narration = voucher.Narration
                },
                new JournalLine
                {
                    JournalID = journal.JournalID,
                    AccountID = customerAccount.AccountID,
                    Debit = 0,
                    Credit = payment.Amount,
                    PostingDate = payment.PaymentDate,
                    Narration = voucher.Narration
                }
            };

                    _db.JournalLines.AddRange(lines);

                    // Mark Payment Posted
                    payment.IsPostedToAccounts = true;
                    voucher.IsPosted = true;
                    voucher.PostedAt = DateTime.UtcNow;

                    await _db.SaveChangesAsync();
                    await tx.CommitAsync();
                }
                catch
                {
                    await tx.RollbackAsync();
                    throw;
                }
            });
        }


    }
}
