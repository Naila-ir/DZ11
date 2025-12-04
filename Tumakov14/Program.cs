using Tumakov14.Classes;
using Tumakov14.Enumes;

namespace Tumakov14
{
    class Program
    {
        static void Main()
        {
            // Упр 14.1
            Console.WriteLine("Упражнение 14.1");
            var account = new BankAccount(1500m, AccountType.Current)
            {
                AccountHolder = "Ибатуллина Наиля"
            };
            account.Deposit(250m);
            account.Withdraw(400m);
            account.DumpToScreen();

            // Упр 14.2
            Console.WriteLine("\nУпражнение 14.2");
            var r = new Rational(1, 3);
            Console.WriteLine($"Пример рационального числа: {r}");
            var devAttributes = (DeveloperInfoAttribute[])Attribute.GetCustomAttributes(typeof(Rational), typeof(DeveloperInfoAttribute));
            foreach (var attr in devAttributes)
            {
                var dateText = string.IsNullOrWhiteSpace(attr.Date) ? "" : $", дата: {attr.Date}";
                Console.WriteLine($"Разработчик класса: {attr.DeveloperName}{dateText}");
            }

            // Дз 14.1
            Console.WriteLine("\nДомашнее задание 14.1");
            var building = new Building(60, 20, 80, 4);
            Console.WriteLine($"Пример здания: №{building.BuildingNum}");
            var buildingAttrs = (DeveloperInfoAttribute[])Attribute.GetCustomAttributes(typeof(Building), typeof(DeveloperInfoAttribute));
            foreach (var attr in buildingAttrs)
            {
                var orgText = string.IsNullOrWhiteSpace(attr.Organization) ? "" : $", организация: {attr.Organization}";
                var dateText = string.IsNullOrWhiteSpace(attr.Date) ? "" : $", дата: {attr.Date}";
                Console.WriteLine($"Разработчик класса Building: {attr.DeveloperName}{orgText}{dateText}");
            }
            Console.WriteLine("\nИнформация о здании:");
            building.PrintInfo();
        }
    }
}
