namespace Tumakov13.Classes
{
    public class BankTransaction
    {
        public decimal Amount { get; }
        public DateTime Date { get; }
        public BankTransaction(decimal amount)
        {
            Amount = amount;
            Date = DateTime.Now;
        }
        public void DisplayInfo()
        {
            string action = Amount >= 0 ? "Пополнение" : "Снятие";
            Console.WriteLine($"{Date:dd.MM.yyyy HH:mm:ss} - {action} {Math.Abs(Amount):C}");
        }
    }
}
