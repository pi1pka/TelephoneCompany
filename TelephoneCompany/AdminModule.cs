using System;
using System.Collections.Generic;

namespace TelephoneCompany
{
    internal partial class Program
    {
        // M1.3. Администрирование
        static void AdminMenu(
            bool isAllowed,
            Dictionary<string, Subscriber> subscribers,
            List<Service> services,
            List<Payment> payments)
        {
            if (!isAllowed)
                return;

            while (true)
            {
                Console.WriteLine("\nАДМИНИСТРИРОВАНИЕ");
                Console.WriteLine("1. Управление абонентами");
                Console.WriteLine("2. Управление услугами");
                Console.WriteLine("3. Ежемесячное списание");
                Console.WriteLine("4. Финансовый учёт");
                Console.WriteLine("5. Популярные услуги");
                Console.WriteLine("0. Выход");

                Console.Write("Выберите действие: ");
                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        ManageSubscribers(subscribers);
                        break;

                    case "2":
                        ManageServices(services, subscribers);
                        break;

                    case "3":
                        decimal total = MonthlyWriteOff(
                            DateTime.Today, subscribers, services, payments);

                        Console.WriteLine($"Всего списано: {total} руб.");
                        break;

                    case "4":
                        Console.WriteLine(
                            FinancialReport(DateTime.Today, payments));
                        break;

                    case "5":
                        Console.WriteLine("\nПОПУЛЯРНЫЕ УСЛУГИ");

                        var rating = PopularServices(
                            DateTime.Today, payments);

                        if (rating.Count == 0)
                        {
                            Console.WriteLine("Покупок пока нет.");
                        }
                        else
                        {
                            foreach (var item in rating)
                            {
                                Console.WriteLine(
                                    $"{item.Name} — покупок: {item.Count}");
                            }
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

        // M1.3.1. Управление абонентами
        static void ManageSubscribers(
            Dictionary<string, Subscriber> subscribers)
        {
            Console.WriteLine("\nСПИСОК АБОНЕНТОВ");

            foreach (Subscriber subscriber in subscribers.Values)
            {
                Console.WriteLine(
                    $"{subscriber.Phone} | {subscriber.Name} | " +
                    $"Баланс: {subscriber.Balance} руб.");
            }

            Console.WriteLine("\n1. Добавить абонента");
            Console.WriteLine("2. Изменить данные абонента");
            Console.WriteLine("3. Удалить абонента");
            Console.WriteLine("0. Назад");

            Console.Write("Выберите действие: ");
            string choice = Console.ReadLine() ?? "";

            if (choice == "0")
                return;

            Console.Write("Введите номер телефона: ");
            string phone = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    if (!System.Text.RegularExpressions.Regex.IsMatch(
                            phone, @"^[0-9]{11}$") ||
                            subscribers.ContainsKey(phone))
                    {
                        Console.WriteLine("Некорректный или занятый номер.");
                        return;
                    }

                    Console.Write("Введите ФИО: ");
                    string name = Console.ReadLine() ?? "";

                    subscribers.Add(phone, new Subscriber
                    {
                        Phone = phone,
                        Name = name,
                        Balance = 0m
                    });

                    Console.WriteLine("Абонент добавлен.");
                    break;

                case "2":
                    if (subscribers.TryGetValue(phone, out var subscriber))
                    {
                        Console.Write("Введите новое ФИО: ");
                        subscriber.Name = Console.ReadLine() ?? "";

                        Console.WriteLine("Данные изменены.");
                    }
                    else
                    {
                        Console.WriteLine("Абонент не найден.");
                    }
                    break;

                case "3":
                    if (subscribers.Remove(phone))
                        Console.WriteLine("Абонент удалён.");
                    else
                        Console.WriteLine("Абонент не найден.");
                    break;

                default:
                    Console.WriteLine("Неверный выбор.");
                    break;
            }
        }

        // M1.3.2. Управление услугами
        static void ManageServices(
            List<Service> services,
            Dictionary<string, Subscriber> subscribers)
        {
            Console.WriteLine("\nСПИСОК УСЛУГ");

            foreach (Service item in services)
            {
                Console.WriteLine(
                    $"{item.Id}. {item.Name} — {item.Price} руб.");
            }

            Console.WriteLine("\n1. Добавить услугу");
            Console.WriteLine("2. Изменить услугу");
            Console.WriteLine("3. Удалить услугу");
            Console.WriteLine("0. Назад");

            Console.Write("Выберите действие: ");
            string choice = Console.ReadLine() ?? "";

            if (choice == "0")
                return;

            Console.Write("Введите ID услуги: ");

            if (!int.TryParse(Console.ReadLine(), out int id) || id <= 0)
            {
                Console.WriteLine("Некорректный ID.");
                return;
            }

            Service? service = services.Find(s => s.Id == id);

            switch (choice)
            {
                case "1":
                    if (service != null)
                    {
                        Console.WriteLine("Такой ID уже существует.");
                        return;
                    }

                    Console.Write("Введите название услуги: ");
                    string name = Console.ReadLine() ?? "";

                    Console.Write("Введите стоимость: ");

                    if (decimal.TryParse(Console.ReadLine(), out decimal price)
                        && price >= 0)
                    {
                        services.Add(new Service(id, name, price));
                        Console.WriteLine("Услуга добавлена.");
                    }
                    else
                    {
                        Console.WriteLine("Некорректная стоимость.");
                    }
                    break;

                case "2":
                    if (service == null)
                    {
                        Console.WriteLine("Услуга не найдена.");
                        return;
                    }

                    Console.Write("Введите новое название: ");
                    string newName = Console.ReadLine() ?? "";

                    Console.Write("Введите новую стоимость: ");

                    if (decimal.TryParse(Console.ReadLine(),
                        out decimal newPrice) && newPrice >= 0)
                    {
                        service.Name = newName;
                        service.Price = newPrice;

                        Console.WriteLine("Услуга изменена.");
                    }
                    else
                    {
                        Console.WriteLine("Некорректная стоимость.");
                    }
                    break;

                case "3":
                    if (service == null)
                    {
                        Console.WriteLine("Услуга не найдена.");
                        return;
                    }

                    foreach (Subscriber subscriber in subscribers.Values)
                    {
                        if (subscriber.ServiceIds.Contains(id))
                        {
                            Console.WriteLine(
                                "Нельзя удалить подключённую услугу.");
                            return;
                        }
                    }

                    services.Remove(service);
                    Console.WriteLine("Услуга удалена.");
                 break;
                default:
                    Console.WriteLine("Неверный выбор.");
                    break;

            }
        }
    }
}