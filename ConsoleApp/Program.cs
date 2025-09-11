class Program
{
    static void Main()
    {
        var machine = new VendingMachine();
        string adminPassword = "admin123"; // тестовый пароль для вхождения в админ консоль

        while (true)
        {
            Console.WriteLine("\n--- Вендинговый автомат ---");
            Console.WriteLine("1. Показать товары");
            Console.WriteLine("2. Вставить деньги");
            Console.WriteLine("3. Выбрать товар");
            Console.WriteLine("4. Получить сдачу");
            Console.WriteLine("5. Отменить операцию");
            Console.WriteLine("6. Админ-режим");
            Console.WriteLine("7. Выход");
            Console.Write("Выберите действие: ");

            string input = Console.ReadLine();
            if (!int.TryParse(input, out int choice)) continue;

            switch (choice)
            {
                case 1:
                    machine.ShowProducts();
                    break;

                case 2:
                    Console.Write("Введите номинал монеты (10, 100, 500, 1000, 5000): ");
                    if (decimal.TryParse(Console.ReadLine(), out decimal coin))
                    {
                        machine.InsertCoin(coin);
                    }
                    else
                    {
                        Console.WriteLine("Некорректная сумма.");
                    }
                    break;

                case 3:
                    machine.ShowProducts();
                    Console.Write("Введите номер товара: ");
                    if (int.TryParse(Console.ReadLine(), out int index) && index >= 1)
                    {
                        machine.BuyProduct(index - 1);
                    }
                    else
                    {
                        Console.WriteLine("Неверный номер.");
                    }
                    break;

                case 4:
                    machine.ReturnChange();
                    break;

                case 5:
                    machine.Cancel();
                    break;

                case 6:
                    Console.Write("Введите пароль администратора: ");
                    string pass = Console.ReadLine();
                    if (pass == adminPassword)
                    {
                        machine.AdminMode();
                    }
                    else
                    {
                        Console.WriteLine("Неверный пароль.");
                    }
                    break;

                case 7:
                    Console.WriteLine("До свидания!");
                    return;

                default:
                    Console.WriteLine("Неверный выбор.");
                    break;
            }
        }
    }
}