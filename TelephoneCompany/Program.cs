// Информационная система телефонной компании
// Лабораторная работа №4
// Вариант 26 — Телефонная компания
using System;
using System.Collections.Generic;

namespace TelephoneCompany
{
    internal partial class Program
    {
        // M1. Главный модуль
        static void Main()
        {
            Console.Title = "Информационная система телефонной компании";
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Вас приветствует телефонная компания!!");
            Console.ResetColor();
            Console.WriteLine("Система управления абонентами и услугами связи");
            Console.WriteLine("----------------------------------------");

            var subscribers = new Dictionary<string, Subscriber>
            {
                {
                    "79001234567",
                    new Subscriber
                    {
                        Phone = "79001234567",
                        Name = "Иван Иванов",
                        Balance = 500m,
                        ServiceIds = new List<int> { 1 }
                    }
                }
            };

            var services = new List<Service>
            {
                new Service(1, "Основной тариф", 300m),
                new Service(2, "Дополнительные 5 ГБ", 100m),
                new Service(3, "Дополнительные 100 минут", 150m),
                new Service(4, "Безлимитные SMS", 50m)
            };

            var payments = new List<Payment>();

            while (true)
            {
                Console.WriteLine("\nТЕЛЕФОННАЯ КОМПАНИЯ");

                string role = Authorization(
                    subscribers, out string phone);

                if (role == "Admin")
                {
                    Console.WriteLine(
                        "Вход выполнен как администратор.");

                    AdminMenu(
                        true, subscribers, services, payments);
                }
                else if (role == "User")
                {
                    Console.WriteLine(
                        "Вход выполнен как абонент.");

                    Console.WriteLine($"Номер телефона: {phone}");

                    UserMenu(
                        phone, subscribers, services, payments);
                }
                else
                {
                    Console.WriteLine("Ошибка авторизации!");
                }

                Console.WriteLine("\n1. Войти в другую учётную запись");
                Console.WriteLine("0. Завершить программу");
                Console.Write("Выберите действие: ");

                if (Console.ReadLine() != "1")
                    return;
            }
        }

        // M1.1. Авторизация
        static string Authorization(
            Dictionary<string, Subscriber> subscribers,
            out string phone)
        {
            phone = "";

            ReadCredentials(out string login, out string password);

            if (CheckCredentials(login, password, subscribers))
            {
                string role = GetRole(login);

                if (role == "User")
                    phone = login;

                return role;
            }

            return "Denied";
        }

        // M1.1.1. Ввод учётных данных
        static void ReadCredentials(
            out string login,
            out string password)
        {
            Console.Write("Введите логин: ");
            login = Console.ReadLine() ?? "";

            Console.Write("Введите пароль: ");
            password = Console.ReadLine() ?? "";
        }

        // M1.1.2. Проверка логина и пароля
        static bool CheckCredentials(
            string login,
            string password,
            Dictionary<string, Subscriber> subscribers)
        {
            if (login == "admin")
                return password == "admin123";

            return subscribers.ContainsKey(login) &&
                   password == "1234";
        }

        // M1.1.3. Определение роли
        static string GetRole(string login)
        {
            if (login == "admin")
                return "Admin";

            return "User";
        }
    }
}