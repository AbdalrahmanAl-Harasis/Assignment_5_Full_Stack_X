using Assignment_5_Full_Stack_X.Classes;
using Assignment_5_Full_Stack_X.Abstraction;

BankAccountBase mySavings = new SavingsAccount(BankHelper.GenerateAccountNumber(), 1000);
BankAccountBase myCurrent = new CurrentAccount(BankHelper.GenerateAccountNumber(), 200);

mySavings.Deposit(500);
mySavings.Withdraw(2000); 
mySavings.PrintDetails();

Console.WriteLine("------------------");

myCurrent.Deposit(100);
myCurrent.Withdraw(700); 
myCurrent.PrintDetails();