using ATM_System.Enums;

namespace ATM_System.Models
{
    // ============================================================
    //  TRANSACTION — sealed class
    //  sealed: no class can inherit from Transaction.
    //  Encapsulation: all fields are read-only after creation.
    // ============================================================
    public sealed class Transaction
    {
        // readonly: set once in constructor, never changed
        public readonly TransactionType Type;
        public readonly double Amount;
        public readonly DateTime Timestamp;
        public readonly string Description;

        public Transaction(TransactionType type, double amount, string description)
        {
            Type = type;
            Amount = amount;
            Timestamp = DateTime.Now;
            Description = description;
        }

        public void Print()
        {
            Console.WriteLine($"  [{Timestamp:HH:mm:ss}] {Type,-12} | {Amount,10:C} | {Description}");
        }
    }

}