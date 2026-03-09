namespace Assignment_5_Full_Stack_X.Classes
{
    public static class BankHelper
    {
        public const string BankName = "Mini Bank";

        public static string GenerateAccountNumber()
        {
            Random res = new Random();
            return res.Next(100000, 999999).ToString();
        }

        public static bool ValidateAmount(decimal amount)
        {
            return amount > 0;
        }

        public static string FormatCurrency(decimal amount)
        {
            return amount.ToString("N2");
        }
    }
}