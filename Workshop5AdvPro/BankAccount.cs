using System;

namespace Workshop5AdvPro
{
    internal class BankAccount
    {
        private readonly string _accountNumber;
        private double _balance;

        public string AccountNumber => _accountNumber;

        public double Balance
        {
            get => _balance;
            private set
            {
                if (value <= 0)
                    throw new ArgumentException("Balance must be greater than zero.");
                _balance = value;
            }
        }

        public BankAccount(string accountNumber, double initialBalance)
        {
            if (string.IsNullOrWhiteSpace(accountNumber))
                throw new ArgumentException("Account number must be provided.", nameof(accountNumber));
            _accountNumber = accountNumber;
            Balance = initialBalance; // validated by setter
        }

        public void Deposit(double amount)
        {
            if (amount <= 0) throw new ArgumentException("Deposit amount must be positive.");
            // safe to add because Deposit amount > 0 and Balance > 0
            _balance += amount;
        }

        public void Withdraw(double amount)
        {
            if (amount <= 0) throw new ArgumentException("Withdrawal amount must be positive.");
            if (amount >= _balance) throw new InvalidOperationException("Insufficient funds or withdrawal would reduce balance to zero.");
            _balance -= amount;
        }

        public override string ToString()
        {
            return $"Account Number: {AccountNumber}, Balance: {Balance:C}";
        }
    }
}