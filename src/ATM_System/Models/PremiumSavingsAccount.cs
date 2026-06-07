namespace ATM_System.Models
{
    // ============================================================
    //  PREMIUM SAVINGS ACCOUNT — inherits SavingsAccount
    //  Multi-level Inheritance: PremiumSavings → SavingsAccount → BankAccount
    // ============================================================
    public class PremiumSavingsAccount : SavingsAccount
    {
        public double CashbackRate { get; private set; }

        public PremiumSavingsAccount(string ownerName, string accountNumber, double initialDeposit)
            : base(ownerName, accountNumber, initialDeposit, interestRate: 0.05) // 5% interest
        {
            CashbackRate = 0.01; // 1% cashback on withdrawals
        }

        // Polymorphism: override Withdraw to add cashback feature
        public override void Withdraw(double amount)
        {
            base.Withdraw(amount); // call SavingsAccount's Withdraw first

            double cashback = amount * CashbackRate;
            Balance += cashback;
            LogTransaction($"Cashback earned: {cashback:C} | New Balance: {Balance:C}");
            Console.WriteLine($"🎁 Cashback of {cashback:C} earned!");
        }
    }

}