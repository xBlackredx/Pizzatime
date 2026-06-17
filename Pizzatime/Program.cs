using System;
using System.Collections.Generic;
using System.Threading;

class Pizza
{
    public string name;
    public int price;

    public Pizza(string name, int price)
    {
        this.name = name;
        this.price = price;
    }
}

class Order
{
    public int id;
    public string customerName;
    public List<Pizza> pizzas = new List<Pizza>();
    public bool isReady = false;

    public Order(int orderId, string customerName)
    {
        this.id = orderId;
        this.customerName = customerName;
    }

    public void AddPizza(Pizza pizza)
    {
        pizzas.Add(pizza);
    }

    public int GetTotal()
    {
        int total = 0;
        for (int i = 0; i < pizzas.Count; i++)
        {
            total = total + pizzas[i].price;
        }
        return total;
    }
}

class Pizzeria
{
    public List<Order> orders = new List<Order>();
    public int nextId = 1;
    public List<Pizza> menu = new List<Pizza>();

    public Pizzeria()
    {
        // Меню пицц
        menu.Add(new Pizza("Маргарита", 450));
        menu.Add(new Pizza("Пепперони", 550));
        menu.Add(new Pizza("Гавайская", 500));
        menu.Add(new Pizza("Четыре сыра", 600));
        menu.Add(new Pizza("Мясная", 650));
        menu.Add(new Pizza("Диабло (острая)", 580));
        menu.Add(new Pizza("Вегетарианская", 480));
        menu.Add(new Pizza("Карбонара", 520));
    }

    public void ShowMenu()
    {
        Console.WriteLine();
        Console.WriteLine("МЕНЮ PIZZA TIME");
        Console.WriteLine("------------------------------");
        for (int i = 0; i < menu.Count; i++)
        {
            Console.WriteLine((i + 1) + ". " + menu[i].name + " - " + menu[i].price + " руб.");
        }
        Console.WriteLine("------------------------------");
    }

    public Order CreateOrderInteractive()
    {
        Console.WriteLine();
        Console.Write("Введите ваше имя для заказа: ");
        string name = Console.ReadLine();

        Order newOrder = new Order(nextId, name);
        orders.Add(newOrder);
        Console.WriteLine();
        Console.WriteLine("Заказ #" + nextId + " создан для " + name);

        while (true)
        {
            ShowMenu();
            Console.Write("Выберите номер пиццы (или 0, чтобы завершить заказ): ");
            string choice = Console.ReadLine();

            if (choice == "0")
            {
                break;
            }

            try
            {
                int index = int.Parse(choice) - 1;
                if (index >= 0 && index < menu.Count)
                {
                    Pizza selectedPizza = menu[index];
                    newOrder.AddPizza(selectedPizza);
                    Console.WriteLine("Добавлено: " + selectedPizza.name);
                }
                else
                {
                    Console.WriteLine("Нет такой пиццы в меню!");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Пожалуйста, введите число!");
            }
        }

        if (newOrder.pizzas.Count == 0)
        {
            Console.WriteLine("Заказ отменен (пустой).");
            orders.Remove(newOrder);
            return null;
        }
        return newOrder;
    }

    public void CookOrder(Order order)
    {
        Console.WriteLine();
        Console.WriteLine("Повар начал готовить заказ #" + order.id + "...");
        Thread.Sleep(3000);
        order.isReady = true;
        ShowBillboard(order);
    }

    public void ShowBillboard(Order order)
    {
        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine("ТАБЛО ГОТОВЫХ ЗАКАЗОВ");
        Console.WriteLine("========================================");
        Console.WriteLine("ЗАКАЗ #" + order.id + ": " + order.customerName.ToUpper());
        Console.WriteLine("ВАША ПИЦЦА ГОТОВА! ЗАБИРАЙТЕ!");
        Console.WriteLine("========================================");

        Console.WriteLine();
        Console.WriteLine("Ваш чек:");
        for (int i = 0; i < order.pizzas.Count; i++)
        {
            Console.WriteLine("   - " + order.pizzas[i].name + ": " + order.pizzas[i].price + " руб.");
        }
        Console.WriteLine("   ИТОГО: " + order.GetTotal() + " руб.");
        Console.WriteLine("========================================");
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Pizzeria shop = new Pizzeria();
        Console.WriteLine("Добро пожаловать в PIZZA TIME!");

        Order currentOrder = shop.CreateOrderInteractive();

        if (currentOrder != null)
        {
            Console.WriteLine();
            Console.Write("Нажмите Enter, чтобы отправить заказ на кухню...");
            Console.ReadLine();

            shop.CookOrder(currentOrder);

            Console.WriteLine();
            Console.Write("Нажмите Enter, чтобы забрать пиццу и выйти...");
            Console.ReadLine();

            Console.WriteLine("Спасибо, что выбрали нас!");
        }
    }
}