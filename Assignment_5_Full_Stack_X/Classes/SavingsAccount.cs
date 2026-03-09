using Assignment_5_Full_Stack_X.Abstraction;

namespace Assignment_5_Full_Stack_X.Classes
{
    public class SavingsAccount : BankAccountBase
    {
        public SavingsAccount(string accNum, decimal initialBalance)
            : base(accNum, initialBalance) { }

        public override void Withdraw(decimal amount)
        {
            if (amount <= Balance)
            {
                Balance -= amount;
            }
            else
            {
                Console.WriteLine("Insufficient funds in Savings.");
            }
        }
    }
}