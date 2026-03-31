using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BillingERP.DL.Entities
{
    public class JournalLine
    {
        public long JournalLineID { get; set; }

        // FK
        public long JournalID { get; set; }
        public int AccountID { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Debit { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Credit { get; set; }

        [MaxLength(500)]
        public string? Narration { get; set; }

        // PartyType: Customer / Vendor
        [MaxLength(50)]
        public string? PartyType { get; set; }

        public long? PartyID { get; set; }

        [MaxLength(50)]
        public string? CostCenter { get; set; }

        public DateTime PostingDate { get; set; }

        // Navigation
        public JournalEntry JournalEntry { get; set; } = null!;
        public Account Account { get; set; } = null!;
    }
}
