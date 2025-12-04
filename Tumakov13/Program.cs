using Tumakov13.Classes;
using Tumakov13.Enumes;

namespace Tumakov13
{
    class Program
    {
        static void Main()
        {
            //Упр. 13.1
            Console.WriteLine("Упражнение 13.1");
            BankAccount account = new BankAccount(1000m, AccountType.Savings);
            account.PrintInfo();
            account.Deposit(500m);
            account.Withdraw(200m);
            account.Withdraw(100m);
            account.Deposit(350m);
            Console.WriteLine("\nТекущий баланс:");
            account.PrintInfo();
            account.ShowTransactions();

            //Упр. 13.2
            Console.WriteLine("Упражнение 13.2");
            var firstTransaction = account[0];
            Console.Write("\nПервая операция через индексатор: ");
            firstTransaction.DisplayInfo();

            //Дз 13.1
            Console.WriteLine("Домашнее задание 13.1");
            Building b1 = new Building(60, 20, 80, 4);
            Building b2 = new Building(45, 15, 60, 3);
            Building b3 = new Building(30, 6, 18, 1);
            b1.PrintInfo();
            b2.PrintInfo();
            b3.PrintInfo();

            //Дз 13.2
            Console.WriteLine("\nДомашнее задание 13.2");
            var buildings = new BuildingCollection();
            buildings.Add(b1);
            buildings.Add(b2);
            buildings.Add(b3);
            Console.WriteLine("Доступ к зданию по его номеру через индексатор:");
            var secondBuilding = buildings[b2.BuildingNum];
            secondBuilding.PrintInfo();
        }
    }
}
