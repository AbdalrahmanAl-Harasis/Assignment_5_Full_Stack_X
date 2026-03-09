using Assignment_5_Full_Stack_X.Abstraction;

namespace Assignment_5_Full_Stack_X.Classes
{
    public class CurrentAccount : BankAccountBase
    {
        private const decimal OverdraftLimit = 500;

        public CurrentAccount(string accNum, decimal initialBalance)
            : base(accNum, initialBalance) { }

        public override void Withdraw(decimal amount)
        {
            if (amount <= Balance + OverdraftLimit)
            {
                Balance -= amount;
            }
            else
            {
                Console.WriteLine("Overdraft limit exceeded.");
            }
        }
    }
}