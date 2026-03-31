using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BillingERP.Domain.Entities
{
    public class AccountGroup
    {
        public int AccountGroupID { get; set; }
        public int? ParentGroupID { get; set; }
        public string Name { get; set; } = null!;
        public string? GroupCode { get; set; }
        public string? Description { get; set; }
        public int SortOrder { get; set; }


        public AccountGroup? Parent { get; set; }
        public ICollection<Account>? Accounts { get; set; }
    }


    public class Account
    {
        public int AccountID { get; set; }
        [Required, MaxLength(50)]
        public string AccountCode { get; set; } = null!;
        [Required, MaxLength(250)]
        public string Name { get; set; } = null!;
        public byte AccountType { get; set; } // 1=Asset,2=Liability,3=Equity,4=Income,5=Expense
        public char NormalBalance { get; set; } = 'D';
        public int? AccountGroupID { get; set; }
        public bool IsBankAccount { get; set; }
        public bool IsActive { get; set; } = true;

        public decimal TotalDebit { get; set; }
        public decimal TotalCredit { get; set; }
        public decimal Balance { get; set; }



        public AccountGroup? AccountGroup { get; set; }
        public ICollection<JournalLine>? JournalLines { get; set; }
    }


    public class AccountOpeningBalance
    {
        public int OpeningID { get; set; }
        public int AccountID { get; set; }
        public DateTime AsOfDate { get; set; }
        public decimal Amount { get; set; }
        public DateTime CreatedAt { get; set; }

        public Account Account { get; set; } = null!;
    }


    public class VoucherType
    {
        public int VoucherTypeID { get; set; }
        [Required, MaxLength(50)] public string Code { get; set; } = null!;
        [Required, MaxLength(100)] public string Name { get; set; } = null!;
        public bool AllowsMultipleLines { get; set; } = true;
    }


    public class Voucher
    {
        public long VoucherID { get; set; }
        public int VoucherTypeID { get; set; }

        [Required, MaxLength(100)]
        public string VoucherNo { get; set; } = null!;

        public DateTime VoucherDate { get; set; }
        public string? ReferenceNo { get; set; }
        public string? Narration { get; set; }
        public string? SourceModule { get; set; }
        public long? SourceID { get; set; }

        public bool IsPosted { get; set; }
        public DateTime? PostedAt { get; set; }
        public string CreatedBy { get; set; }

        public VoucherType? VoucherType { get; set; }
        public JournalEntry? JournalEntry { get; set; }
    }



    public class JournalEntry
    {
        public long JournalID { get; set; }
        public long VoucherID { get; set; }

        public DateTime JournalDate { get; set; }
        public string? Narration { get; set; }
        public string CreatedBy { get; set; }

        public Voucher Voucher { get; set; } = null!;
        public ICollection<JournalLine>? JournalLines { get; set; }
    }
}
