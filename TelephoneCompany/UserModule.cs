using System;
using System.Collections.Generic;

namespace TelephoneCompany
{
    internal partial class Program
    {
        // M1.2. Личный кабинет
        static void UserMenu(
            string phone,
            Dictionary<string, Subscriber> subscribers,
            List<Service> services,
            List<Payment> payments)
        {
            while (true)
            {
                Console.WriteLine("\nЛИЧНЫЙ КАБИНЕТ");
                Console.WriteLine("1. Просмотр баланса");
                Console.WriteLine("2. Просмотр услуг");
                Console.WriteLine("3. Покупка услуг");
                Console.WriteLine("0. Выход");

                Console.Write("Выберите действие: ");
                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        decimal balance = ViewBalance(phone, subscribers);
                        Console.WriteLine($"Ваш баланс: {balance} руб.");
                        break;

                    case "2":
                        Console.WriteLine("\nПодключённые услуги:");

                        foreach (Service service in ViewServices(
                            phone, subscribers, services))
                        {
                            Console.WriteLine(
                                $"{service.Name} — {service.Price} руб.");
                        }
                        break;

                    case "3":
                        Console.WriteLine("\nДоступные услуги:");

                        foreach (Service service in services)
                        {
                            Console.WriteLine(
                                $"{service.Id}. {service.Name} — {service.Price} руб.");
                        }

                        Console.Write("Введите ID услуги: ");

                        if (int.TryParse(Console.ReadLine(), out int id))
                        {
                            bool result = BuyService(
                                phone, id, subscribers, services, payments);

                            if (result)
                                Console.WriteLine("Услуга успешно подключена!");
                            else
                                Console.WriteLine("Не удалось подключить услугу.");
                        }
                        else
                        {
                            Console.WriteLine("Некорректный ID услуги.");
                        }
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Неверный выбор.");
                        break;
                }
            }
        }

        // M1.2.1. Просмотр баланса
        static decimal ViewBalance(
            string phone,
            Dictionary<string, Subscriber> subscribers)
        {
            return subscribers[phone].Balance;
        }

        // M1.2.2. Просмотр услуг
        static List<Service> ViewServices(
            string phone,
            Dictionary<string, Subscriber> subscribers,
            List<Service> services)
        {
            return services.FindAll(
                s => subscribers[phone].ServiceIds.Contains(s.Id));
        }

        // M1.2.3. Покупка услуг
        // M1.2.3. Покупка услуг
        static bool BuyService(
            string phone,
            int serviceId,
            Dictionary<string, Subscriber> subscribers,
            List<Service> services,
            List<Payment> payments)
        {
            Subscriber subscriber = subscribers[phone];

            Service? service = services.Find(s => s.Id == serviceId);

            if (service == null)
                return false;

            if (subscriber.ServiceIds.Contains(serviceId))
                return false;

            if (subscriber.Balance < service.Price)
                return false;

            subscriber.Balance -= service.Price;
            subscriber.ServiceIds.Add(serviceId);

            payments.Add(new Payment(
                phone,
                service.Id,
                service.Name,
                service.Price,
                DateTime.Today,
                "Покупка"));

            return true;
        }
    }

    // Класс абонента
    class Subscriber
    {
        public string Phone { get; set; } = "";
        public string Name { get; set; } = "";
        public decimal Balance { get; set; }

        public List<int> ServiceIds { get; set; } = new List<int>();
    }

    // Класс услуги
    class Service
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }

        public Service(int id, string name, decimal price)
        {
            Id = id;
            Name = name;
            Price = price;
        }
    }
}