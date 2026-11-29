using System;
using System.Collections.Generic;
using System.Linq;

namespace TelephoneCompany
{
    internal partial class Program
    {
        // M1.3.3. Ежемесячное списание
        static decimal MonthlyWriteOff(
            DateTime month,
            Dictionary<string, Subscriber> subscribers,
            List<Service> services,
            List<Payment> payments)
        {
            decimal total = 0m;

            foreach (Subscriber subscriber in subscribers.Values)
            {
                var unpaidServices = services.Where(s =>
                    subscriber.ServiceIds.Contains(s.Id) &&
                    !payments.Any(p =>
                        p.Phone == subscriber.Phone &&
                        p.ServiceId == s.Id &&
                        SameMonth(p.Date, month)))
                    .ToList();

                decimal amount = unpaidServices.Sum(s => s.Price);

                if (subscriber.Balance < amount)
                {
                    Console.WriteLine(
                        $"{subscriber.Phone}: недостаточно средств.");
                    continue;
                }

                subscriber.Balance -= amount;
                total += amount;

                foreach (Service service in unpaidServices)
                {
                    payments.Add(new Payment(
                        subscriber.Phone,
                        service.Id,
                        service.Name,
                        service.Price,
                        month,
                        "Ежемесячное списание"));
                }

                Console.WriteLine(
                    $"{subscriber.Phone}: списано {amount} руб.");
            }

            return total;
        }

        // M1.3.4. Финансовый учёт
        static string FinancialReport(
            DateTime month,
            List<Payment> payments)
        {
            var operations = payments
                .Where(p => SameMonth(p.Date, month))
                .ToList();

            decimal purchases = operations
                .Where(p => p.Kind == "Покупка")
                .Sum(p => p.Amount);

            decimal monthly = operations
                .Where(p => p.Kind == "Ежемесячное списание")
                .Sum(p => p.Amount);

            return $"\nФИНАНСОВЫЙ ОТЧЁТ\n" +
                   $"Период: {month:MM.yyyy}\n" +
                   $"Количество операций: {operations.Count}\n" +
                   $"Покупка услуг: {purchases} руб.\n" +
                   $"Ежемесячные списания: {monthly} руб.\n" +
                   $"Общий доход: {purchases + monthly} руб.";
        }

        // M1.3.5. Популярные услуги
        static List<(string Name, int Count)> PopularServices(
            DateTime month,
            List<Payment> payments)
        {
            return payments
                .Where(p => p.Kind == "Покупка" &&
                            SameMonth(p.Date, month))
                .GroupBy(p => p.ServiceId)
                .Select(g => (
                    Name: g.Last().ServiceName,
                    Count: g.Count()))
                .OrderByDescending(s => s.Count)
                .ToList();
        }

        // Вспомогательный метод сравнения месяцев
        static bool SameMonth(DateTime first, DateTime second)
        {
            return first.Year == second.Year &&
                   first.Month == second.Month;
        }
    }

    // Запись финансовой операции
    record Payment(
        string Phone,
        int ServiceId,
        string ServiceName,
        decimal Amount,
        DateTime Date,
        string Kind);
}