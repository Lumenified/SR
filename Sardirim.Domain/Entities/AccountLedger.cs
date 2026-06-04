using System;
using System.Collections.Generic;

namespace Sardirim.Domain.Entities
{
    public enum AccountType
    {
        CashRegister,
        CurrentAccount,
        Supplier,
        Customer
    }

    public enum LedgerEntryType
    {
        Debit = 0,
        Credit = 1
    }

    public enum VoucherType
    {
        CashVoucher,
        JournalVoucher,
        PaymentVoucher,
        ReceiptVoucher
    }

    public class AccountLedger
    {
        public Guid Id { get; set; }
        public string AccountCode { get; set; } = string.Empty;
        public string AccountName { get; set; } = string.Empty;
        public AccountType AccountType { get; set; }
        public string Currency { get; set; } = "TRY";
        public decimal Balance { get; set; }
        public ICollection<AccountEntry> Entries { get; set; } = new List<AccountEntry>();
    }

    public class AccountEntry
    {
        public Guid Id { get; set; }
        public Guid AccountLedgerId { get; set; }
        public AccountLedger AccountLedger { get; set; } = null!;
        public Guid? VoucherId { get; set; }
        public Voucher? Voucher { get; set; }
        public LedgerEntryType EntryType { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime TransactionDate { get; set; }
    }

    public class Voucher
    {
        public Guid Id { get; set; }
        public string VoucherNumber { get; set; } = string.Empty;
        public VoucherType VoucherType { get; set; }
        public DateTime Date { get; set; }
        public decimal TotalAmount { get; set; }
        public string Description { get; set; } = string.Empty;
        public ICollection<AccountEntry> Entries { get; set; } = new List<AccountEntry>();
    }
}
