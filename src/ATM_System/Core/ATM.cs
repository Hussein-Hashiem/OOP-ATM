using ATM_System.Models;

namespace ATM_System.Core
{
    // ============================================================
    //  ATM — main machine class
    //  Encapsulation: manages accounts internally.
    //  Uses Polymorphism: works with BankAccount reference regardless
    //  of whether it's Savings, Checking, or Premium.
    // ============================================================

    public class ATM
    {
        // const: ATM-level limit, known at compile time
        public const double MaxWithdrawalPerTransaction = 5000.0;

        private string _atmId;
        private Dictionary<string, BankAccount> _accounts = new Dictionary<string, BankAccount>();

        public ATM(string atmId)
        {
            _atmId = atmId;
            Console.WriteLine($"🏧 ATM [{_atmId}] is now online.\n");
        }

        // ── Account Management ────────────────────────────────────

        public void RegisterAccount(BankAccount account)
        {
            _accounts[account.AccountNumber] = account;
            Console.WriteLine($"✅ Account [{account.AccountNumber}] registered for {account.OwnerName}.");
        }

        public BankAccount GetAccount(string accountNumber)
        {
            if (_accounts.TryGetValue(accountNumber, out BankAccount account))
                return account;

            Console.WriteLine($"❌ Account [{accountNumber}] not found.");
            return null;
        }

        // ── ATM Operations ────────────────────────────────────────
        // Polymorphism in action: we call Deposit/Withdraw on a BankAccount reference.
        // The actual method that runs depends on the REAL object type at runtime.

        public void Deposit(string accountNumber, double amount)
        {
            BankAccount account = GetAccount(accountNumber);
            account?.Deposit(amount); // calls SavingsAccount.Deposit or CheckingAccount.Deposit
        }

        public void Withdraw(string accountNumber, double amount)
        {
            if (amount > MaxWithdrawalPerTransaction)
            {
                Console.WriteLine($"❌ Cannot withdraw more than {MaxWithdrawalPerTransaction:C} per transaction.");
                return;
            }

            BankAccount account = GetAccount(accountNumber);
            account?.Withdraw(amount); // calls the correct override at runtime
        }

        public void Transfer(string fromAccount, string toAccount, double amount)
        {
            BankAccount source = GetAccount(fromAccount);
            BankAccount destination = GetAccount(toAccount);

            if (source != null && destination != null)
                source.Transfer(amount, destination); // virtual method — can be overridden
        }

        public void PrintStatement(string accountNumber)
        {
            BankAccount account = GetAccount(accountNumber);
            account?.PrintStatement();
        }

        // Method Overloading: print all accounts or just one
        public void PrintAllStatements()
        {
            Console.WriteLine("\n📋 ALL ACCOUNT STATEMENTS:");
            foreach (var account in _accounts.Values)
                account.PrintStatement();
        }
    }

}