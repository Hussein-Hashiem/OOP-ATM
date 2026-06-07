# ATM System — C# OOP Demo Project

A fully structured ATM simulation built in C# to demonstrate all core **Object-Oriented Programming** concepts including Encapsulation, Abstraction, Inheritance, and Polymorphism.

---

## Project Structure

```
ATM_System/
│
├── ATM_System.csproj
│
├── Enums/
│   ├── AccountType.cs            # Savings, Checking
│   └── TransactionType.cs        # Deposit, Withdrawal, Transfer
│
├── Interfaces/
│   └── IBankOperation.cs         # Contract for all bank operations
│
├── Models/
│   ├── BankAccount.cs            # Abstract base class
│   ├── SavingsAccount.cs         # Inherits BankAccount
│   ├── CheckingAccount.cs        # Inherits BankAccount
│   ├── PremiumSavingsAccount.cs  # Inherits SavingsAccount (multi-level)
│   └── Transaction.cs            # Sealed class
│
├── Core/
│   └── ATM.cs                    # Main ATM logic
│
└── Program.cs                    # Entry point
```

---

## OOP Concepts Covered

### 1. Encapsulation
Hiding internal data and exposing it only through controlled access.

```csharp
// balance is private — no direct outside access
private double _balance;

// controlled via property with validation
public double Balance
{
    get { return _balance; }
    protected set
    {
        if (value < 0)
            throw new InvalidOperationException("Balance cannot be negative.");
        _balance = value;
    }
}
```

---

### 2. Abstraction
Hiding complexity and showing only what's necessary.

```csharp
// Interface: defines WHAT, not HOW
public interface IBankOperation
{
    void Deposit(double amount);
    void Withdraw(double amount);
    void Transfer(double amount, BankAccount destination);
    void PrintStatement();
}

// Abstract class: partial implementation, forces children to complete the rest
public abstract class BankAccount : IBankOperation
{
    public abstract void Deposit(double amount);
    public abstract void Withdraw(double amount);
    public virtual void Transfer(...) { ... } // default behavior
}
```

---

### 3. Inheritance
Three types of inheritance are used in this project.

| Type | Classes |
|---|---|
| **Single** | `SavingsAccount` → `BankAccount` |
| **Single** | `CheckingAccount` → `BankAccount` |
| **Hierarchical** | Both `SavingsAccount` and `CheckingAccount` → `BankAccount` |
| **Multi-level** | `PremiumSavingsAccount` → `SavingsAccount` → `BankAccount` |
| **Multiple** | Via `IBankOperation` interface |

```csharp
// Multi-level inheritance chain
public class PremiumSavingsAccount : SavingsAccount  // → SavingsAccount → BankAccount
{
    public override void Withdraw(double amount)
    {
        base.Withdraw(amount);   // calls SavingsAccount.Withdraw
        // then adds cashback logic
    }
}
```

---

### 4. Polymorphism

**Runtime Polymorphism (Method Overriding):**
```csharp
// Same method call — different behavior based on actual object type
BankAccount account1 = new SavingsAccount(...);
BankAccount account2 = new CheckingAccount(...);
BankAccount account3 = new PremiumSavingsAccount(...);

account1.Withdraw(500); // SavingsAccount rules — minimum balance check
account2.Withdraw(500); // CheckingAccount rules — overdraft allowed
account3.Withdraw(500); // PremiumSavingsAccount rules — cashback earned
```

**Compile-time Polymorphism (Method Overloading):**
```csharp
// Same method name, different parameters
public void Deposit(double amount) { ... }
public void Deposit(double amount, string note) { ... }
```

---

### 5. Access Modifiers

| Modifier | Usage in Project |
|---|---|
| `public` | `Balance`, `OwnerName`, `Deposit()` |
| `private` | `_balance`, `_transactionHistory` |
| `protected` | `Balance` setter, `LogTransaction()` |
| `private set` | `OwnerName { get; private set; }` |

---

### 6. Constructors

```csharp
// Parameterized Constructor
public SavingsAccount(string ownerName, string accountNumber, double initialDeposit, double interestRate)
    : base(ownerName, accountNumber, initialDeposit)  // calls parent first
{ ... }

// Copy Constructor
public SavingsAccount(SavingsAccount other)
    : base(other.OwnerName, other.AccountNumber + "_COPY", other.Balance)
{ ... }
```

---

### 7. `readonly` vs `const`

```csharp
// const — compile time, same for all instances
public const double MinimumBalance = 100.0;

// readonly — runtime, set once in constructor, can differ per object
public readonly string AccountNumber;
public readonly DateTime CreatedAt;
```

| | `const` | `readonly` |
|---|---|---|
| Set at | Compile time | Runtime (constructor) |
| Per object | ERROR: Same for all | Can differ |
| Use case | Fixed universal values | Object-specific fixed values |

---

### 8. Sealed Class

```csharp
// Transaction cannot be inherited — its structure is final
public sealed class Transaction
{
    public readonly TransactionType Type;
    public readonly double Amount;
    public readonly DateTime Timestamp;
}
```

---

## How to Run

**Requirements:** .NET 6.0 or later

```bash
# Clone or create the project
dotnet new console -n ATM_System
cd ATM_System

# Copy source files into the project folder
# Then run:
dotnet run
```

---

## Sample Output

```
ATM [ATM-001] is now online.

Account [SAV-001] registered for Ahmed Ali.
Account [CHK-001] registered for Maryam Hassan.
Account [VIP-001] registered for Hussein Kamal.

--- DEPOSITS ---
Deposited $500.00 into Savings Account. New balance: $2,500.00
Deposited $300.00 into Checking Account. New balance: $1,800.00

--- WITHDRAWALS ---
Withdrew $300.00 from Savings Account. New balance: $2,200.00
Withdrew $1,800.00 from Checking Account. New balance: $0.00
WARNING:  Account is in overdraft by $0.00
Withdrew $500.00 from Premium Account. New balance: $11,495.00
Cashback of $5.00 earned!

--- MINIMUM BALANCE PROTECTION ---
ERROR: Cannot withdraw $99,999.00. Minimum balance of $100.00 must be maintained.
```

---

## Class Diagram

```
IBankOperation (interface)
        │
        ▼
  BankAccount (abstract)
  ├── SavingsAccount
  │   └── PremiumSavingsAccount
  └── CheckingAccount

Transaction (sealed)
ATM (core logic)
```

---

## Key Takeaways

- **Encapsulation** protects data integrity — `_balance` can never go negative thanks to the property setter.
- **Abstraction** lets the ATM work with any `BankAccount` type without knowing its internals.
- **Inheritance** eliminates code duplication — `LogTransaction()` and `PrintStatement()` are written once and used by all account types.
- **Polymorphism** makes the system extensible — adding a new account type only requires inheriting `BankAccount` and overriding `Deposit`/`Withdraw`.

---

## Author

Built as a structured OOP learning project in C#.