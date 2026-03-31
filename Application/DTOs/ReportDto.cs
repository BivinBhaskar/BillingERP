using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BillingERP.Application.DTOs
{
    public class AccountGroupDto
    {
        public int AccountGroupID { get; set; }
        public int? ParentGroupID { get; set; }
        public string Name { get; set; } = null!;
        public string? GroupCode { get; set; }
        public string? Description { get; set; }
        public int SortOrder { get; set; }
        public List<AccountDto>? Accounts { get; set; }
    }

    public class AccountDto
    {
        public int AccountID { get; set; }
        public string AccountCode { get; set; } = null!;
        public string Name { get; set; } = null!;

        public byte AccountType { get; set; }
        public char NormalBalance { get; set; }
        public bool IsBankAccount { get; set; }
        public bool IsActive { get; set; }

        // Trial Balance fields (calculated)
        public decimal TotalDebit { get; set; }
        public decimal TotalCredit { get; set; }
        public decimal Balance { get; set; }
    }


    public class VoucherTypeDto
    {
        public int VoucherTypeID { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public bool AllowsMultipleLines { get; set; }
    }

    public class VoucherDto
    {
        public long VoucherID { get; set; }
        public string VoucherNo { get; set; } = null!;
        public DateTime VoucherDate { get; set; }
        public bool IsPosted { get; set; }

        public VoucherTypeDto? VoucherType { get; set; }
        public JournalEntryDto? JournalEntry { get; set; }
    }


    public class JournalEntryDto
    {
        public long JournalID { get; set; }
        public long? VoucherID { get; set; }
        public DateTime JournalDate { get; set; }
        public string? Narration { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }

        public List<JournalLineDto>? JournalLines { get; set; }
    }

    public class JournalLineDto
    {
        public long JournalLineID { get; set; }
        public long JournalID { get; set; }
        public int AccountID { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public string? Narration { get; set; }
        public string? PartyType { get; set; }
        public long? PartyID { get; set; }
        public string? CostCenter { get; set; }
        public DateTime PostingDate { get; set; }

        // 🔹 Add these (required for DayBook)
        public string AccountCode { get; set; } = null!;
        public string AccountName { get; set; } = null!;
        public string? VoucherNo { get; set; }
        public string? SourceModule { get; set; }
    }
}
