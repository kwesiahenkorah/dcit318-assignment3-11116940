
using System;
using System.Collections.Generic;

namespace Question1FinanceApp
{
    // (a) Define core models using records
    public readonly record struct Transaction(
        int Id,
        DateTime Date,
        decimal Amount,
        string Category
    );

    // (b) Interface for payment behavior
    public interface ITransactionProcessor
    {
        void Process(Transaction transaction);
    }

    // (c) Concrete processors
    public sealed class BankTransferProcessor : ITransactionProcessor
    {
        public void Process(Transaction transaction)
        {
            Console.WriteLine($"[BankTransfer] Processing {transaction.Amount:C} for '{transaction.Category}' on {transaction.Date:d}.");
        }
    }

    public sealed class MobileMoneyProcessor : ITransactionProcessor
    {
        public void Process(Transaction transaction)
        {
            Console.WriteLine($"[MoMo] Processing {transaction.Amount:C} for '{transaction.Category}' on {transaction.Date:d}.");
        }
    }

    public sealed class CryptoWalletProcessor : ITransactionProcessor
    {
        public void Process(Transaction transaction)
        {
            Console.WriteLine($"[Crypto] Processing {transaction.Amount:C} for '{transaction.Category}' on {transaction.Date:d}.");
        }
    }

    // (d) Base Account
    public class Account
    {
        public string AccountNumber { get; }
        public decimal Balance { get; protected set; }

        public Account(string accountNumber, decimal initialBalance)
        {
            AccountNumber = accountNumber;
            Balance = initialBalance;
        }

        public virtual void ApplyTransaction(Transaction transaction)
        {
            Balance -= transaction.Amount; // naive deduction
            Console.WriteLine($"[Account] New balance: {Balance:C}");
        }
    }

    // (e) Sealed SavingsAccount with override and guard
    public sealed class SavingsAccount : Account
    {
        public SavingsAccount(string accountNumber, decimal initialBalance) : base(accountNumber, initialBalance) { }

        public override void ApplyTransaction(Transaction transaction)
        {
            if (transaction.Amount > Balance)
            {
                Console.WriteLine("Insufficient funds");
                return;
            }
            Balance -= transaction.Amount;
            Console.WriteLine($"[SavingsAccount] Deducted {transaction.Amount:C}. Updated balance: {Balance:C}");
        }
    }

    // (f) Integrate & simulate
    public class FinanceApp
    {
        private readonly List<Transaction> _transactions = new();

        public void Run()
        {
            // i. Instantiate SavingsAccount
            var account = new SavingsAccount("SA-001", 1000m);
            Console.WriteLine($"Initialized SavingsAccount {account.AccountNumber} with balance {account.Balance:C}\n");

            // ii. Create three Transaction records
            var t1 = new Transaction(1, DateTime.Today, 120.50m, "Groceries");
            var t2 = new Transaction(2, DateTime.Today, 300.00m, "Utilities");
            var t3 = new Transaction(3, DateTime.Today, 200.00m, "Entertainment");

            // iii. Processors
            ITransactionProcessor p1 = new MobileMoneyProcessor();
            ITransactionProcessor p2 = new BankTransferProcessor();
            ITransactionProcessor p3 = new CryptoWalletProcessor();

            p1.Process(t1);
            p2.Process(t2);
            p3.Process(t3);
            Console.WriteLine();

            // iv. Apply each transaction to the SavingsAccount
            account.ApplyTransaction(t1);
            account.ApplyTransaction(t2);
            account.ApplyTransaction(t3);

            // v. Add to _transactions
            _transactions.AddRange(new[] { t1, t2, t3 });

            Console.WriteLine("\nAll transactions recorded:");
            foreach (var tx in _transactions)
            {
                Console.WriteLine($"  - Tx#{tx.Id}: {tx.Category} {tx.Amount:C} on {tx.Date:d}");
            }
        }
    }

    public static class Program
    {
        public static void Main()
        {
            new FinanceApp().Run();
        }
    }
}
