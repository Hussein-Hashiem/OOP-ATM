using ATM_System.Enums;

namespace ATM_System.Models
{
    // ============================================================
    //  CHECKING ACCOUNT — inherits BankAccount
    //  Hierarchical Inheritance: both SavingsAccount and CheckingAccount
    //  inherit from the same parent BankAccount.
    // ============================================================
    public class CheckingAccount : BankAccount
    {
        // Checking-specific: allows overdraft up to a limit
        public double OverdraftLimit { get; private set; }

        public CheckingAccount(string ownerName, string accountNumber, double initialDeposit, double overdraftLimit)
            : base(ownerName, accountNumber, initialDeposit)
        {
            Type = AccountType.Checking;
            OverdraftLimit = overdraftLimit;
        }

        // Polymorphism: override Deposit for checking account
        public override void Deposit(double amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Deposit amount must be positive.");

            Balance += amount;
            LogTransaction($"Deposited {amount:C} | New Balance: {Balance:C}");
            Console.WriteLine($"✅ Deposited {amount:C} into Checking Account. New balance: {Balance:C}");
        }

        // Polymorphism: override Withdraw — checking allows overdraft
        public override void Withdraw(double amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Withdrawal amount must be positive.");

            if (amount > Balance + OverdraftLimit)
            {
                Console.WriteLine($"❌ Cannot withdraw {amount:C}. Exceeds overdraft limit of {OverdraftLimit:C}.");
                return;
            }

            Balance -= amount;
            LogTransaction($"Withdrew {amount:C} | New Balance: {Balance:C}");
            Console.WriteLine($"✅ Withdrew {amount:C} from Checking Account. New balance: {Balance:C}");

            if (Balance < 0)
                Console.WriteLine($"⚠️  Account is in overdraft by {Math.Abs(Balance):C}");
        }
    }

}