public class VendingMachine
{
    private List<Product> products;
    private decimal insertedMoney;
    private decimal collectedMoney;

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
            Console.WriteLine($"Вы купили: {product.Name}. Осталось денег: {insertedMoney:F2} руб.");
            ReturnChange();
        }
        else
        {
            Console.WriteLine($"Недостаточно средств. Нужно ещё: {product.Price - insertedMoney:F2} руб.");
        }
    }

    public void ReturnChange()
    {
        if (insertedMoney > 0)
        {
            Console.WriteLine($"Возвращаем сдачу: {insertedMoney:F2} руб.");
            insertedMoney = 0;
        }
        else
        {
            Console.WriteLine("Сдача не требуется.");
        }
    }

    public void Cancel()
    {
        if (insertedMoney > 0)
        {
            Console.WriteLine($"Операция отменена. Возвращаем: {insertedMoney:F2} руб.");
            insertedMoney = 0;
        }
        else
        {
            Console.WriteLine("Нет внесённых средств.");
        }
    }

    // Админ-режим
    public void AdminMode()
    {
        Console.WriteLine("\n=== Админ-режим ===");
        Console.WriteLine("1. Пополнить товары");
        Console.WriteLine("2. Собрать деньги");
        Console.WriteLine("3. Просмотреть собранные деньги");
        Console.Write("Выберите действие: ");

        if (int.TryParse(Console.ReadLine(), out int choice))
        {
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
                default:
                    Console.WriteLine("Неверный выбор.");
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
                Console.WriteLine($"Товар пополнен. Теперь доступно: {products[index - 1].Quantity} шт.");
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
        Console.WriteLine($"Извлечено: {collectedMoney:F2} руб.");
        collectedMoney = 0;
    }
}