using Assignment_5_Full_Stack_X.Classes;

namespace Assignment_5_Full_Stack_X.Abstraction
{
    public abstract class BankAccountBase
    {
        public string AccountNumber { get; set; }
        private decimal _balance;

        public decimal Balance
        {
            get => _balance;
            protected set
            {
                if (value >= 0) _balance = value;
                else Console.WriteLine("Error: Balance cannot be negative.");
            }
        }

        public BankAccountBase(string accNum, decimal initialBalance)
        {
            AccountNumber = accNum;
            Balance = initialBalance;
        }

        public virtual void Deposit(decimal amount)
        {
            if (BankHelper.ValidateAmount(amount))
            {
                Balance += amount;
                Console.WriteLine($"Deposited: {BankHelper.FormatCurrency(amount)}");
            }
        }

        public abstract void Withdraw(decimal amount);

        public void PrintDetails()
        {
            Console.WriteLine($"Account: {AccountNumber} | Balance: {BankHelper.FormatCurrency(Balance)}");
        }
    }
}