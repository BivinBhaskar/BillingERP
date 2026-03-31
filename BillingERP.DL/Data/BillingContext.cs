//using BillingERP.Lib.Models;
//using BillingERP.DL.Entities;
//using Microsoft.EntityFrameworkCore;
//using System;

//namespace BillingERP.DL.Data
//{
//    public class BillingContext : DbContext
//    {
//        public BillingContext(DbContextOptions<BillingContext> options) : base(options) { }

//        // existing business DbSets
//        public DbSet<User> User { get; set; } = null!;
//        public DbSet<Customer> Customer { get; set; } = null!;
//        public DbSet<Product> Product { get; set; } = null!;
//        public DbSet<Vendor> Vendor { get; set; } = null!;
//        public DbSet<Expense> Expense { get; set; } = null!;
//        public DbSet<Order> Orders { get; set; } = null!;
//        public DbSet<OrderItem> OrderItems { get; set; } = null!;
//        public DbSet<Invoice> Invoices { get; set; } = null!;
//        public DbSet<Payment> Payment { get; set; }
//        public DbSet<Stock> Stock { get; set; } = null!;
//        public DbSet<ProductConversion> ProductConversion { get; set; }
//        // accounting DbSets
//        public DbSet<AccountGroup> AccountGroups { get; set; } = null!;
//        public DbSet<Account> Accounts { get; set; } = null!;
//        public DbSet<AccountOpeningBalance> AccountOpeningBalances { get; set; } = null!;
//        public DbSet<VoucherType> VoucherTypes { get; set; } = null!;
//        public DbSet<Voucher> Vouchers { get; set; } = null!;
//        public DbSet<JournalEntry> JournalEntries { get; set; } = null!;
//        public DbSet<JournalLine> JournalLines { get; set; } = null!;


//        protected override void OnModelCreating(ModelBuilder modelBuilder)
//        {
//            base.OnModelCreating(modelBuilder);

//            // Map correct tables
//            modelBuilder.Entity<Expense>().ToTable("Expense");
//            modelBuilder.Entity<Stock>().ToTable("Stock");

//            // Correct FK mapping - THIS REMOVES ExpenseID1
//            modelBuilder.Entity<Stock>()
//                .HasOne(i => i.Expense)
//                .WithMany(e => e.Items)
//                .HasForeignKey(i => i.ExpenseID)
//                .OnDelete(DeleteBehavior.Cascade);

//            // Existing User Mapping
//            modelBuilder.Entity<User>(entity =>
//            {
//                entity.HasKey(e => e.UserID);
//                entity.Property(e => e.UserName).HasMaxLength(50).IsRequired();
//                entity.Property(e => e.Password).HasMaxLength(500).IsRequired();
//                entity.Property(e => e.Email).HasMaxLength(50);
//                entity.Property(e => e.IsAdmin).HasDefaultValue(false);
//                entity.Property(e => e.IsActive).HasDefaultValue(true);
//                entity.Property(e => e.CreatedDate).HasDefaultValueSql("GETDATE()");
//            });

//            // ---------- Accounting minimal configuration ----------

//            // AccountGroup
//            modelBuilder.Entity<AccountGroup>(b =>
//            {
//                b.HasKey(x => x.AccountGroupID);
//                b.Property(x => x.Name).HasMaxLength(200).IsRequired();

//                b.HasOne(x => x.Parent)
//                 .WithMany()
//                 .HasForeignKey(x => x.ParentGroupID)
//                 .OnDelete(DeleteBehavior.Restrict);

//                b.HasMany(x => x.Accounts)
//                 .WithOne(a => a.AccountGroup)
//                 .HasForeignKey(a => a.AccountGroupID)
//                 .OnDelete(DeleteBehavior.Restrict);
//            });

//            modelBuilder.Entity<Account>(b =>
//            {
//                b.HasKey(x => x.AccountID);
//                b.Property(x => x.AccountCode).HasMaxLength(50).IsRequired();
//                b.HasIndex(x => x.AccountCode).IsUnique();
//                b.Property(x => x.Name).HasMaxLength(250).IsRequired();
//                b.Property(x => x.IsActive).HasDefaultValue(true);
//            });


//            // VoucherType
//            modelBuilder.Entity<VoucherType>(b =>
//            {
//                b.HasKey(x => x.VoucherTypeID);
//                b.Property(x => x.Code).HasMaxLength(50).IsRequired();
//                b.Property(x => x.Name).HasMaxLength(100).IsRequired();
//                b.HasIndex(x => x.Code).IsUnique();
//            });

//            modelBuilder.Entity<Voucher>(b =>
//            {
//                b.HasKey(x => x.VoucherID);
//                b.Property(x => x.VoucherNo).HasMaxLength(100).IsRequired();
//                b.HasIndex(x => new { x.VoucherTypeID, x.VoucherNo }).IsUnique();

//                b.HasOne(v => v.VoucherType)
//                 .WithMany()
//                 .HasForeignKey(v => v.VoucherTypeID)
//                 .OnDelete(DeleteBehavior.Restrict);

//                b.HasOne(v => v.JournalEntry)
//                 .WithOne(j => j.Voucher)
//                 .HasForeignKey<JournalEntry>(j => j.VoucherID)
//                 .OnDelete(DeleteBehavior.Cascade);
//            });


//            modelBuilder.Entity<JournalEntry>(b =>
//            {
//                b.HasKey(j => j.JournalID);
//                b.Property(j => j.Narration).HasMaxLength(1000);
//            });


//            // JournalLine
//            modelBuilder.Entity<JournalLine>(b =>
//            {
//                b.HasKey(l => l.JournalLineID);
//                b.Property(l => l.Debit).HasColumnType("decimal(18,2)").HasDefaultValue(0m);
//                b.Property(l => l.Credit).HasColumnType("decimal(18,2)").HasDefaultValue(0m);
//                b.Property(l => l.Narration).HasMaxLength(500);
//                b.HasOne(l => l.Account)
//                 .WithMany(a => a.JournalLines)
//                 .HasForeignKey(l => l.AccountID)
//                 .OnDelete(DeleteBehavior.Restrict);
//                b.HasIndex(l => l.AccountID);
//                b.HasIndex(l => l.PostingDate);
//            });

//            // (Optional) Seed a few voucher types if you want them present immediately
//            modelBuilder.Entity<VoucherType>().HasData(
//                new VoucherType { VoucherTypeID = 1, Code = "SALES", Name = "Sales Invoice", AllowsMultipleLines = true },
//                new VoucherType { VoucherTypeID = 2, Code = "RCPT", Name = "Receipt / Payment Received", AllowsMultipleLines = true },
//                new VoucherType { VoucherTypeID = 3, Code = "PMT", Name = "Payment to Supplier", AllowsMultipleLines = true },
//                new VoucherType { VoucherTypeID = 4, Code = "EXP", Name = "Expense", AllowsMultipleLines = true },
//                new VoucherType { VoucherTypeID = 5, Code = "JOUR", Name = "Journal", AllowsMultipleLines = true }
//            );
//        }
//    }
//}




using BillingERP.Lib.Models;
using BillingERP.DL.Entities;
using Microsoft.EntityFrameworkCore;

namespace BillingERP.DL.Data
{
    public class BillingContext : DbContext
    {
        public BillingContext(DbContextOptions<BillingContext> options)
            : base(options) { }

        // ===============================
        // Business DbSets
        // ===============================
        public DbSet<User> User { get; set; } = null!;
        public DbSet<Customer> Customer { get; set; } = null!;
        public DbSet<Product> Product { get; set; } = null!;
        public DbSet<Vendor> Vendor { get; set; } = null!;
        public DbSet<Expense> Expense { get; set; } = null!;
        public DbSet<Order> Orders { get; set; } = null!;
        public DbSet<OrderItem> OrderItems { get; set; } = null!;
        public DbSet<Invoice> Invoices { get; set; } = null!;
        public DbSet<Payment> Payment { get; set; } = null!;
        public DbSet<Stock> Stock { get; set; } = null!;
        public DbSet<ProductConversion> ProductConversion { get; set; } = null!;
        public DbSet<ProductVariant> ProductVariants { get; set; }

        // ===============================
        // Accounting DbSets
        // ===============================
        public DbSet<AccountGroup> AccountGroups { get; set; } = null!;
        public DbSet<Account> Accounts { get; set; } = null!;
        public DbSet<AccountOpeningBalance> AccountOpeningBalances { get; set; } = null!;
        public DbSet<VoucherType> VoucherTypes { get; set; } = null!;
        public DbSet<Voucher> Vouchers { get; set; } = null!;
        public DbSet<JournalEntry> JournalEntries { get; set; } = null!;
        public DbSet<JournalLine> JournalLines { get; set; } = null!;
       





        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===============================
            // Business mappings
            // ===============================
            modelBuilder.Entity<Expense>().ToTable("Expense");
            modelBuilder.Entity<Stock>().ToTable("Stock");
            modelBuilder.Entity<Product>()
         .Property(p => p.Category)
         .HasConversion<int>();

            modelBuilder.Entity<Product>()
                .Property(p => p.Gender)
                .HasConversion<int>();

            modelBuilder.Entity<Product>()
                .Property(p => p.Status)
                .HasConversion<int>();

            modelBuilder.Entity<ProductVariant>()
                .Property(v => v.Size)
                .HasConversion<int>();  

            modelBuilder.Entity<Stock>()
                .HasOne(s => s.Expense)
                .WithMany(e => e.Items)
                .HasForeignKey(s => s.ExpenseID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.UserID);
                entity.Property(e => e.UserName).HasMaxLength(50).IsRequired();
                entity.Property(e => e.Password).HasMaxLength(500).IsRequired();
                entity.Property(e => e.Email).HasMaxLength(50);
                entity.Property(e => e.IsAdmin).HasDefaultValue(false);
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("GETDATE()");
            });

            // ===============================
            // Accounting mappings
            // ===============================

            // AccountGroup (with parent)
            modelBuilder.Entity<AccountGroup>(b =>
            {
                b.HasKey(x => x.AccountGroupID);
                b.Property(x => x.Name).HasMaxLength(200).IsRequired();

                b.HasOne(x => x.Parent)
                 .WithMany()
                 .HasForeignKey(x => x.ParentGroupID)
                 .OnDelete(DeleteBehavior.Restrict);

                b.HasMany(x => x.Accounts)
                 .WithOne(a => a.AccountGroup)
                 .HasForeignKey(a => a.AccountGroupID)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // Account
            modelBuilder.Entity<Account>(b =>
            {
                b.HasKey(x => x.AccountID);
                b.Property(x => x.AccountCode).HasMaxLength(50).IsRequired();
                b.HasIndex(x => x.AccountCode).IsUnique();
                b.Property(x => x.Name).HasMaxLength(250).IsRequired();
                b.Property(x => x.IsActive).HasDefaultValue(true);
            });

            // AccountOpeningBalance
            modelBuilder.Entity<AccountOpeningBalance>(b =>
            {
                b.HasKey(x => x.OpeningID);
                b.Property(x => x.Amount).HasColumnType("decimal(18,2)");

                b.HasOne(x => x.Account)
                 .WithMany()
                 .HasForeignKey(x => x.AccountID)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // VoucherType
            modelBuilder.Entity<VoucherType>(b =>
            {
                b.HasKey(x => x.VoucherTypeID);
                b.Property(x => x.Code).HasMaxLength(50).IsRequired();
                b.Property(x => x.Name).HasMaxLength(100).IsRequired();
                b.HasIndex(x => x.Code).IsUnique();
            });

            // Voucher (1–1 JournalEntry)
            modelBuilder.Entity<Voucher>(b =>
            {
                b.HasKey(x => x.VoucherID);
                b.Property(x => x.VoucherNo).HasMaxLength(100).IsRequired();
                b.HasIndex(x => new { x.VoucherTypeID, x.VoucherNo }).IsUnique();
                b.HasIndex(x => new { x.SourceModule, x.SourceID });

                b.HasOne(v => v.VoucherType)
                 .WithMany()
                 .HasForeignKey(v => v.VoucherTypeID)
                 .OnDelete(DeleteBehavior.Restrict);

                b.HasOne(v => v.JournalEntry)
                 .WithOne(j => j.Voucher)
                 .HasForeignKey<JournalEntry>(j => j.VoucherID)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            // JournalEntry
            modelBuilder.Entity<JournalEntry>(b =>
            {
                b.HasKey(j => j.JournalID);
                b.Property(j => j.Narration).HasMaxLength(1000);

                b.HasMany(j => j.JournalLines)
                 .WithOne(l => l.JournalEntry)
                 .HasForeignKey(l => l.JournalID)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            // JournalLine
            modelBuilder.Entity<JournalLine>(b =>
            {
                b.HasKey(l => l.JournalLineID);
                b.Property(l => l.Debit).HasColumnType("decimal(18,2)").HasDefaultValue(0m);
                b.Property(l => l.Credit).HasColumnType("decimal(18,2)").HasDefaultValue(0m);
                b.Property(l => l.Narration).HasMaxLength(500);

                b.HasOne(l => l.Account)
                 .WithMany(a => a.JournalLines)
                 .HasForeignKey(l => l.AccountID)
                 .OnDelete(DeleteBehavior.Restrict);

                b.HasIndex(l => l.AccountID);
                b.HasIndex(l => l.PostingDate);
            });

            // ===============================
            // Seed Voucher Types
            // ===============================
            modelBuilder.Entity<VoucherType>().HasData(
                new VoucherType { VoucherTypeID = 1, Code = "SALES", Name = "Sales Invoice", AllowsMultipleLines = true },
                new VoucherType { VoucherTypeID = 2, Code = "RCPT", Name = "Receipt / Payment Received", AllowsMultipleLines = true },
                new VoucherType { VoucherTypeID = 3, Code = "PMT", Name = "Payment to Supplier", AllowsMultipleLines = true },
                new VoucherType { VoucherTypeID = 4, Code = "EXP", Name = "Expense", AllowsMultipleLines = true },
                new VoucherType { VoucherTypeID = 5, Code = "JOUR", Name = "Journal", AllowsMultipleLines = true }
            );
        }
    }
}
