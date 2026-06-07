using ATM_System.Core;
using ATM_System.Models;

namespace ATM_System
{
    // ============================================================
    //  PROGRAM — Entry Point
    // ============================================================
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("╔═══════════════════════════════════╗");
            Console.WriteLine("║        ATM SYSTEM — OOP Demo      ║");
            Console.WriteLine("╚═══════════════════════════════════╝\n");

            // Create ATM
            ATM atm = new ATM("ATM-001");

            // ── Create Accounts (Parameterized Constructors) ──────
            SavingsAccount ahmedSavings = new SavingsAccount("Ahmed Ali", "SAV-001", 2000, 0.03);
            CheckingAccount maryamChecking = new CheckingAccount("Maryam Hassan", "CHK-001", 1500, 500);
            PremiumSavingsAccount vipAccount = new PremiumSavingsAccount("Hussein Kamal", "VIP-001", 10000);

            // ── Copy Constructor Demo ─────────────────────────────
            SavingsAccount ahmedCopy = new SavingsAccount(ahmedSavings);
            Console.WriteLine($"\n📄 Copy of Ahmed's account created: {ahmedCopy.AccountNumber}");

            // ── Register Accounts ─────────────────────────────────
            Console.WriteLine();
            atm.RegisterAccount(ahmedSavings);
            atm.RegisterAccount(maryamChecking);
            atm.RegisterAccount(vipAccount);

            // ── Deposit ───────────────────────────────────────────
            Console.WriteLine("\n--- DEPOSITS ---");
            atm.Deposit("SAV-001", 500);
            atm.Deposit("CHK-001", 300);
            atm.Deposit("VIP-001", 2000);

            // Method Overloading: deposit with a note
            ahmedSavings.Deposit(200, "Monthly savings");

            // ── Withdraw ──────────────────────────────────────────
            Console.WriteLine("\n--- WITHDRAWALS ---");
            atm.Withdraw("SAV-001", 300);
            atm.Withdraw("CHK-001", 1800); // uses overdraft
            atm.Withdraw("VIP-001", 500);  // gets cashback (PremiumSavings override)

            // ── Transfer ──────────────────────────────────────────
            Console.WriteLine("\n--- TRANSFER ---");
            atm.Transfer("SAV-001", "CHK-001", 200);

            // ── Interest (Savings-specific method) ────────────────
            Console.WriteLine("\n--- INTEREST ---");
            ahmedSavings.ApplyInterest();
            vipAccount.ApplyInterest();

            // ── Minimum Balance Protection ────────────────────────
            Console.WriteLine("\n--- MINIMUM BALANCE PROTECTION ---");
            atm.Withdraw("SAV-001", 99999); // should be blocked

            // ── const demo ────────────────────────────────────────
            Console.WriteLine($"\n📌 Minimum Balance (const): {BankAccount.MinimumBalance:C}");
            Console.WriteLine($"📌 Max Withdrawal per TX (const): {ATM.MaxWithdrawalPerTransaction:C}");

            // ── Print Statements ──────────────────────────────────
            Console.WriteLine("\n--- STATEMENTS ---");
            atm.PrintAllStatements();

            Console.WriteLine("\n✅ Demo complete. Press any key to exit...");
            Console.ReadKey();
        }
    }
}