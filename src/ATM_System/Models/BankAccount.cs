using ATM_System.Enums;
using ATM_System.Interfaces;

namespace ATM_System.Models
{
    // ============================================================
    //  ABSTRACT CLASS — BankAccount
    //  Abstraction: hides internal complexity, exposes only essentials.
    //  Encapsulation: balance is private, accessed via property.
    //  Base for Inheritance: SavingsAccount and CheckingAccount inherit from it.
    // ============================================================
    public abstract class BankAccount : IBankOperation
    {
        // ── Constants ────────────────────────────────────────────
        // const: known at compile time, same for every account
        public const double MinimumBalance = 100.0;

        // ── Fields ───────────────────────────────────────────────
        // Encapsulation: balance is private — no direct outside access
        private double _balance;

        // readonly: set once in constructor, never changed after
        public readonly string AccountNumber;
        public readonly DateTime CreatedAt;

        // ── Properties ───────────────────────────────────────────
        // Encapsulation: controlled read access to balance
        public double Balance
        {
            get { return _balance; }
            protected set  // only this class and children can set it
            {
                if (value < 0)
                    throw new InvalidOperationException("Balance cannot be negative.");
                _balance = value;
            }
        }

        public string OwnerName { get; private set; }   // readable everywhere, set only here
        public AccountType Type { get; protected set; }

        // Transaction history — encapsulated list
        private List<string> _transactionHistory = new List<string>();

        // ── Constructor ──────────────────────────────────────────
        // Parameterized constructor: every account needs owner + number + initial deposit
        protected BankAccount(string ownerName, string accountNumber, double initialDeposit)
        {
            OwnerName = ownerName;
            AccountNumber = accountNumber;
            CreatedAt = DateTime.Now;
            Balance = initialDeposit;

            LogTransaction($"Account opened with initial deposit: {initialDeposit:C}");
        }

        // ── Abstract Methods ─────────────────────────────────────
        // Abstraction: every account type MUST implement these differently
        public abstract void Deposit(double amount);
        public abstract void Withdraw(double amount);

        // ── Virtual Method ───────────────────────────────────────
        // Polymorphism: child classes CAN override this if needed
        public virtual void Transfer(double amount, BankAccount destination)
        {
            Withdraw(amount);
            destination.Deposit(amount);
            LogTransaction($"Transferred {amount:C} to account {destination.AccountNumber}");
        }

        // ── Concrete Method ──────────────────────────────────────
        // Shared behavior for all account types — no need to override
        public void PrintStatement()
        {
            Console.WriteLine("─────────────────────────────────────────");
            Console.WriteLine($"  Account Owner  : {OwnerName}");
            Console.WriteLine($"  Account Number : {AccountNumber}");
            Console.WriteLine($"  Account Type   : {Type}");
            Console.WriteLine($"  Current Balance: {Balance:C}");
            Console.WriteLine($"  Opened On      : {CreatedAt:dd/MM/yyyy}");
            Console.WriteLine("  Transaction History:");
            foreach (var entry in _transactionHistory)
                Console.WriteLine($"    → {entry}");
            Console.WriteLine("─────────────────────────────────────────");
        }

        // ── Protected Helper ─────────────────────────────────────
        // Encapsulation: only this class and children can log transactions
        protected void LogTransaction(string message)
        {
            _transactionHistory.Add($"[{DateTime.Now:HH:mm:ss}] {message}");
        }
    }
}