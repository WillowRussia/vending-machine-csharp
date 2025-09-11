public class VendingMachine
{
    private List<Product> products;
    private decimal insertedMoney;
    private decimal collectedMoney;
    private decimal changeToReturn; 

    public VendingMachine()
    {
        products = new List<Product>
        {
            new Product("Чипсы", 50.00m, 10),
            new Product("Вода", 30.00m, 15),
            new Product("Шоколадка", 60.00m, 8),
            new Product("Кофе", 45.00m, 12),
            new Product("Газировка", 40.00m, 10)
        };
        insertedMoney = 0;
        collectedMoney = 0;
        changeToReturn = 0;
    }

    public void ShowProducts()
    {
        Console.WriteLine("\n=== Доступные товары ===");
        for (int i = 0; i < products.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {products[i]}");
        }
        Console.WriteLine("========================");
    }

    public void InsertCoin(decimal coin)
    {
        if (coin == 10 || coin == 100 || coin == 500 || coin == 1000 || coin == 5000)
        {
            insertedMoney += coin;
            Console.WriteLine($"Внесено: {coin} руб. Всего: {insertedMoney:F2} руб.");
        }
        else
        {
            Console.WriteLine("Монета не поддерживается. Допустимые: 10, 100, 500, 1000, 5000 руб.");
        }
    }

    public void BuyProduct(int index)
    {
        if (index < 0 || index >= products.Count)
        {
            Console.WriteLine("Неверный номер товара.");
            return;
        }

        var product = products[index];
        if (product.Quantity <= 0)
        {
            Console.WriteLine("Товар закончился.");
            return;
        }

        if (insertedMoney >= product.Price)
        {
            insertedMoney -= product.Price;
            collectedMoney += product.Price;
            product.Quantity--;
            changeToReturn += insertedMoney; 
            insertedMoney = 0;
            Console.WriteLine($"Вы купили: {product.Name}. Сдача будет доступна для вывода.");
        }
        else
        {
            Console.WriteLine($"Недостаточно средств. Нужно ещё: {product.Price - insertedMoney:F2} руб.");
        }
    }

    public void ReturnChange()
    {
        if (changeToReturn > 0)
        {
            Console.WriteLine($"Выдана сдача: {changeToReturn:F2} руб.");
            changeToReturn = 0;
        }
        else
        {
            Console.WriteLine("Нет сдачи для выдачи.");
        }
    }

    public void Cancel()
    {
        if (insertedMoney > 0)
        {
            changeToReturn += insertedMoney;
            Console.WriteLine($"Операция отменена. {insertedMoney:F2} руб. добавлены к сдаче.");
            insertedMoney = 0;
        }
        else
        {
            Console.WriteLine("Нет внесённых средств для отмены.");
        }
    }

    public void AdminMode()
    {
        Console.WriteLine("\nВход в админ-режим...");
        string password = "admin123"; 
        Console.Write("Введите пароль: ");
        if (Console.ReadLine() != password)
        {
            Console.WriteLine("Доступ запрещён.");
            return;
        }

        Console.WriteLine("Добро пожаловать в админ-панель!");

        while (true)
        {
            Console.WriteLine("\n--- Админ-меню ---");
            Console.WriteLine("1. Пополнить товары");
            Console.WriteLine("2. Собрать деньги");
            Console.WriteLine("3. Просмотреть собранные деньги");
            Console.WriteLine("4. Просмотреть все товары");
            Console.WriteLine("5. Выход из админ-режима");
            Console.Write("Выберите действие: ");

            string input = Console.ReadLine();
            if (!int.TryParse(input, out int choice))
            {
                Console.WriteLine("Некорректный ввод.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    RestockProducts();
                    break;

                case 2:
                    CollectMoney();
                    break;

                case 3:
                    Console.WriteLine($"Собрано денег: {collectedMoney:F2} руб.");
                    break;

                case 4:
                    ShowProducts();
                    break;

                case 5:
                    Console.WriteLine("Выход из админ-режима.");
                    return;

                default:
                    Console.WriteLine("Неверный выбор. Попробуйте снова.");
                    break;
            }
        }
    }

    private void RestockProducts()
    {
        ShowProducts();
        Console.Write("Введите номер товара для пополнения: ");
        if (int.TryParse(Console.ReadLine(), out int index) && index >= 1 && index <= products.Count)
        {
            Console.Write("Введите количество для добавления: ");
            if (int.TryParse(Console.ReadLine(), out int amount) && amount > 0)
            {
                products[index - 1].Quantity += amount;
                Console.WriteLine($"Товар '{products[index - 1].Name}' пополнен на {amount} шт.");
            }
            else
            {
                Console.WriteLine("Некорректное количество.");
            }
        }
        else
        {
            Console.WriteLine("Неверный номер товара.");
        }
    }

    private void CollectMoney()
    {
        if (collectedMoney > 0)
        {
            Console.WriteLine($"Извлечено: {collectedMoney:F2} руб.");
            collectedMoney = 0;
        }
        else
        {
            Console.WriteLine("Касса пуста.");
        }
    }
}