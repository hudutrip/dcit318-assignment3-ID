using System;
using System.Collections.Generic;

namespace FinanceManagementSystem
{
    // Record for Transaction
    public record Transaction(int Id, DateTime Date, decimal Amount, string Category);

    // Interface for transaction processing
    public interface ITransactionProcessor
    {
        void Process(Transaction transaction);
    }

    // Concrete class for BankTransferProcessor
    public class BankTransferProcessor : ITransactionProcessor
    {
        public void Process(Transaction transaction)
        {
            Console.WriteLine($"Processing bank transfer: {transaction.Amount:C} for {transaction.Category}");
        }
    }

    // Concrete class for MobileMoneyProcessor
    public class MobileMoneyProcessor : ITransactionProcessor
    {
        public void Process(Transaction transaction)
        {
            Console.WriteLine($"Processing mobile money payment: {transaction.Amount:C} for {transaction.Category}");
        }
    }

    // Concrete class for CryptoWalletProcessor
    public class CryptoWalletProcessor : ITransactionProcessor
    {
        public void Process(Transaction transaction)
        {
            Console.WriteLine($"Processing crypto wallet transaction: {transaction.Amount:C} for {transaction.Category}");
        }
    }

    // Base Account class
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
            Balance -= transaction.Amount;
            Console.WriteLine($"Transaction applied. New balance: {Balance:C}");
        }
    }

    // Sealed SavingsAccount class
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
                Console.WriteLine("Insufficient funds for transaction!");
            }
            else
            {
                Balance -= transaction.Amount;
                Console.WriteLine($"Savings account transaction applied. New balance: {Balance:C}");
            }
        }
    }

    // FinanceApp class to integrate and simulate the system
    public class FinanceApp
    {
        private List<Transaction> _transactions;

        public FinanceApp()
        {
            _transactions = new List<Transaction>();
        }

        public void Run()
        {
            // Instantiate SavingsAccount
            SavingsAccount account = new SavingsAccount("SA12345", 1000m);
            Console.WriteLine($"Initial account balance: {account.Balance:C}");

            // Create transaction processors
            ITransactionProcessor mobileProcessor = new MobileMoneyProcessor();
            ITransactionProcessor bankProcessor = new BankTransferProcessor();
            ITransactionProcessor cryptoProcessor = new CryptoWalletProcessor();

            // Create sample transactions
            Transaction transaction1 = new Transaction(1, DateTime.Now, 200m, "Groceries");
            Transaction transaction2 = new Transaction(2, DateTime.Now, 150m, "Utilities");
            Transaction transaction3 = new Transaction(3, DateTime.Now, 300m, "Entertainment");

            // Process and apply transactions
            Console.WriteLine("\nProcessing transactions:");
            mobileProcessor.Process(transaction1);
            account.ApplyTransaction(transaction1);
            _transactions.Add(transaction1);

            bankProcessor.Process(transaction2);
            account.ApplyTransaction(transaction2);
            _transactions.Add(transaction2);

            cryptoProcessor.Process(transaction3);
            account.ApplyTransaction(transaction3);
            _transactions.Add(transaction3);

            // Display all transactions
            Console.WriteLine("\nTransaction history:");
            foreach (var transaction in _transactions)
            {
                Console.WriteLine($"ID: {transaction.Id}, Date: {transaction.Date}, Amount: {transaction.Amount:C}, Category: {transaction.Category}");
            }
        }

        public static void Main(string[] args)
        {
            FinanceApp app = new FinanceApp();
            app.Run();
        }
    }
}
