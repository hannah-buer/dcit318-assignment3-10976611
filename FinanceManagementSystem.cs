using System;
using System.Collections.Generic;

namespace DCIT318Assignment3
{
    // Question 1: Finance Management System

    // a. Transaction record
    public record Transaction(int Id, DateTime Date, decimal Amount, string Category);

    // b. ITransactionProcessor interface
    public interface ITransactionProcessor
    {
        void Process(Transaction transaction);
    }

    // c. Concrete implementations of ITransactionProcessor
    public class BankTransferProcessor : ITransactionProcessor
    {
        public void Process(Transaction transaction)
        {
            Console.WriteLine($"Processing Bank Transfer: Amount = ${transaction.Amount:F2}, Category = {transaction.Category}");
        }
    }

    public class MobileMoneyProcessor : ITransactionProcessor
    {
        public void Process(Transaction transaction)
        {
            Console.WriteLine($"Processing Mobile Money: Amount = ${transaction.Amount:F2}, Category = {transaction.Category}");
        }
    }

    public class CryptoWalletProcessor : ITransactionProcessor
    {
        public void Process(Transaction transaction)
        {
            Console.WriteLine($"Processing Crypto Wallet: Amount = ${transaction.Amount:F2}, Category = {transaction.Category}");
        }
    }

    // d. Base Account class
    public class Account
    {
        public string AccountNumber { get; private set; }
        public decimal Balance { get; protected set; }

        public Account(string accountNumber, decimal initialBalance)
        {
            AccountNumber = accountNumber;
            Balance = initialBalance;
        }

        public virtual void ApplyTransaction(Transaction transaction)
        {
            Balance -= transaction.Amount;
        }
    }

    // e. Sealed SavingsAccount class
    public sealed class SavingsAccount : Account
    {
        public SavingsAccount(string accountNumber, decimal initialBalance) 
            : base(accountNumber, initialBalance)
        {
        }

        public override void ApplyTransaction(Transaction transaction)
        {
            if (transaction.Amount > Balance)
            {
                Console.WriteLine("Insufficient funds");
            }
            else
            {
                base.ApplyTransaction(transaction);
                Console.WriteLine($"Transaction applied. Updated balance: ${Balance:F2}");
            }
        }
    }

    // f. FinanceApp class
    public class FinanceApp
    {
        private List<Transaction> _transactions = new List<Transaction>();

        public void Run()
        {
            // i. Instantiate SavingsAccount
            var savingsAccount = new SavingsAccount("ACC001", 1000m);
            Console.WriteLine($"Initial balance: ${savingsAccount.Balance:F2}");
            Console.WriteLine();

            // ii. Create three Transaction records
            var transaction1 = new Transaction(1, DateTime.Now, 150m, "Groceries");
            var transaction2 = new Transaction(2, DateTime.Now, 200m, "Utilities");
            var transaction3 = new Transaction(3, DateTime.Now, 75m, "Entertainment");

            // iii. Create processors
            var mobileMoneyProcessor = new MobileMoneyProcessor();
            var bankTransferProcessor = new BankTransferProcessor();
            var cryptoWalletProcessor = new CryptoWalletProcessor();

            // Process and apply transactions
            Console.WriteLine("Processing transactions:");
            
            // Transaction 1 with MobileMoneyProcessor
            mobileMoneyProcessor.Process(transaction1);
            savingsAccount.ApplyTransaction(transaction1);
            _transactions.Add(transaction1);
            Console.WriteLine();

            // Transaction 2 with BankTransferProcessor
            bankTransferProcessor.Process(transaction2);
            savingsAccount.ApplyTransaction(transaction2);
            _transactions.Add(transaction2);
            Console.WriteLine();

            // Transaction 3 with CryptoWalletProcessor
            cryptoWalletProcessor.Process(transaction3);
            savingsAccount.ApplyTransaction(transaction3);
            _transactions.Add(transaction3);
            Console.WriteLine();

            Console.WriteLine($"Final balance: ${savingsAccount.Balance:F2}");
            Console.WriteLine($"Total transactions processed: {_transactions.Count}");
        }
    }

    // Main class for Finance Management System
    public class FinanceManagementProgram
    {
        public static void Main()
        {
            Console.WriteLine("=== QUESTION 1: Finance Management System ===");
            Console.WriteLine();
            
            var financeApp = new FinanceApp();
            financeApp.Run();
            
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}
