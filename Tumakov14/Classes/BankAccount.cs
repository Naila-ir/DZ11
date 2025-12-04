using System.Diagnostics;
using Tumakov14.Enumes;

namespace Tumakov14.Classes
{
    public class BankAccount
    {

        private static int _lastAccountNumber = 1;
        public int AccountNumber { get; private set; }
        public decimal Balance { get; private set; }
        public AccountType AccountType { get; private set; }
        public string AccountHolder { get; set; } = "Не указан";

        // Список для хранения всех транзакций по этому счёту
        private readonly List<BankTransaction> transactions = new();

        // Индексатор (упр. 13.2) для доступа к любой транзакции по её порядковому номеру
        public BankTransaction this[int index]
        {
            get
            {
                if (index < 0 || index >= transactions.Count)
                    throw new IndexOutOfRangeException("Индекс операции вне диапазона.");
                return transactions[index];
            }
        }
        public BankAccount()
        {
            AccountNumber = GenerateAccountNumber();
            Balance = 0m;
            AccountType = AccountType.Current;
        }
        public BankAccount(decimal balance)
        {
            AccountNumber = GenerateAccountNumber();
            Balance = balance;
            AccountType = AccountType.Current;
        }
        public BankAccount(AccountType accountType)
        {
            AccountNumber = GenerateAccountNumber();
            Balance = 0m;
            AccountType = accountType;
        }
        public BankAccount(decimal balance, AccountType accountType)
        {
            AccountNumber = GenerateAccountNumber();
            Balance = balance;
            AccountType = accountType;
        }

        /// <summary> Генерация уникального номера счёта </summary>
        private static int GenerateAccountNumber()
        {
            return _lastAccountNumber++;
        }

        /// <summary> Пополнение счета </summary>
        public void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Сумма пополнения должна быть положительной.");
            Balance += amount;

            // создаём и сохраняем транзакцию
            BankTransaction transaction = new BankTransaction(amount);
            transactions.Add(transaction);
        }

        /// <summary> Снятие средств </summary>
        public bool Withdraw(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Сумма снятия должна быть положительной.");
            if (amount > Balance)
                return false;
            Balance -= amount;

            // создаём транзакцию со знаком минус
            BankTransaction transaction = new BankTransaction(-amount);
            transactions.Add(transaction);
            return true;
        }

        /// <summary> Показывает все транзакции для данного счета </summary>
        public void ShowTransactions()
        {
            Console.WriteLine($"\nИстория операций по счету {AccountNumber}:");
            foreach (BankTransaction t in transactions)
            {
                t.DisplayInfo();
            }
        }

        [Conditional("DEBUG_ACCOUNT")]
        public void DumpToScreen()
        {
            Console.WriteLine($"Держатель: {AccountHolder}");
            Console.WriteLine($"Номер: {AccountNumber}");
            Console.WriteLine($"Тип: {AccountType}");
            Console.WriteLine($"Баланс: {Balance:C}");
            Console.WriteLine($"Количество операций: {transactions.Count}");
        }
    }

}
