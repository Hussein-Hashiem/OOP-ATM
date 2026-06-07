using ATM_System.Models;

namespace ATM_System.Interfaces
{
    // ============================================================
    //  INTERFACE — IBankOperation
    //  Abstraction: defines WHAT operations a bank account must support
    //  without caring HOW each account type implements them.
    //  Represents a "can do" relationship.
    // ============================================================
    public interface IBankOperation
    {
        void Deposit(double amount);
        void Withdraw(double amount);
        void Transfer(double amount, BankAccount destination);
        void PrintStatement();
    }
}