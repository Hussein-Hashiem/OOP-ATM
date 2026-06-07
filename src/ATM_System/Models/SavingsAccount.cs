using ATM_System.Enums;

namespace ATM_System.Models
{
    // ============================================================
    //  SAVINGS ACCOUNT — inherits BankAccount
    //  Inheritance: gets all BankAccount members automatically.
    //  Polymorphism: overrides Deposit and Withdraw with its own rules.
    // ============================================================
    public class SavingsAccount : BankAccount
    {
        // Savings-specific field
        private double _interestRate;

        public double InterestRate
        {
            get { return _interestRate; }
            set
            {
                // Validation inside property setter — Encapsulation
                if (value < 0 || value > 1)
                    throw new ArgumentException("Interest rate must be between 0 and 1.");
                _interestRate = value;
            }
        }

        // Parameterized constructor — calls parent constructor with base(...)
        public SavingsAccount(string ownerName, string accountNumber, double initialDeposit, double interestRate)
            : base(ownerName, accountNumber, initialDeposit)  // parent constructor runs first
        {
            Type = AccountType.Savings;
            InterestRate = interestRate;
        }

        // Copy constructor — creates a new account from an existing one
        public SavingsAccount(SavingsAccount other)
            : base(other.OwnerName, other.AccountNumber + "_COPY", other.Balance)
        {
            Type = AccountType.Savings;
            InterestRate = other.InterestRate;
        }

        // Polymorphism: override Deposit with savings-specific behavior
        public override void Deposit(double amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Deposit amount must be positive.");

            Balance += amount;
            LogTransaction($"Deposited {amount:C} | New Balance: {Balance:C}");
            Console.WriteLine($"✅ Deposited {amount:C} into Savings Account. New balance: {Balance:C}");
        }

        // Polymorphism: override Withdraw with savings-specific rules
        public override void Withdraw(double amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Withdrawal amount must be positive.");

            if (Balance - amount < MinimumBalance)  // uses const from parent
            {
                Console.WriteLine($"❌ Cannot withdraw {amount:C}. Minimum balance of {MinimumBalance:C} must be maintained.");
                return;
            }

            Balance -= amount;
            LogTransaction($"Withdrew {amount:C} | New Balance: {Balance:C}");
            Console.WriteLine($"✅ Withdrew {amount:C} from Savings Account. New balance: {Balance:C}");
        }

        // Savings-specific method — not in parent
        public void ApplyInterest()
        {
            double interest = Balance * InterestRate;
            Balance += interest;
            LogTransaction($"Interest applied: {interest:C} | New Balance: {Balance:C}");
            Console.WriteLine($"💰 Interest of {interest:C} applied. New balance: {Balance:C}");
        }

        // Polymorphism: Method Overloading — different ways to deposit
        public void Deposit(double amount, string note)
        {
            Deposit(amount);
            LogTransaction($"Note: {note}");
        }
    }

}