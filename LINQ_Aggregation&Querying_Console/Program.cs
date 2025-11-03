using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ_Aggregation_Querying_Console
{
    internal class Program
    {

        static void Main(string[] args)
        {
            List<Person> people = new List<Person>
    {
        new Person { Id = 1, Name = "Alice", Age = 30, Email = "alice@example.com" },
        new Person { Id = 2, Name = "Bob", Age = 25, Email = "" },
        new Person { Id = 3, Name = "Charlie", Age = 35, Email = "charlie@example.com" },
        new Person { Id = 4, Name = "Diana", Age = 40, Email = "diana@example.com" }
    };

            List<Order> orders = new List<Order>
    {
        new Order { OrderId = 1, PersonId = 1, Amount = 100, OrderDate = new DateTime(2025, 01, 15) },
        new Order { OrderId = 2, PersonId = 2, Amount = 50,  OrderDate = new DateTime(2025, 02, 20) },
        new Order { OrderId = 3, PersonId = 1, Amount = 75,  OrderDate = new DateTime(2025, 03, 05) },
        new Order { OrderId = 4, PersonId = 3, Amount = 120, OrderDate = new DateTime(2025, 03, 15) },
        new Order { OrderId = 5, PersonId = 4, Amount = 200, OrderDate = new DateTime(2025, 04, 10) }
    };

            // === Aggregation ===
            Console.WriteLine("=== Aggregation Operations ===");

            var personOrders = from p in people
                               join o in orders on p.Id equals o.PersonId into ordersGroup
                               select new
                               {
                                   PersonName = p.Name,
                                   OrderCount = ordersGroup.Count(),
                                   TotalAmount = ordersGroup.Select(x => x.Amount).DefaultIfEmpty(0).Sum(),
                                   MinAmount = ordersGroup.Select(x => x.Amount).DefaultIfEmpty(0).Min(),
                                   MaxAmount = ordersGroup.Select(x => x.Amount).DefaultIfEmpty(0).Max(),
                                   AvgAmount = ordersGroup.Select(x => x.Amount).DefaultIfEmpty(0).Average()
                               };

            foreach (var item in personOrders)
            {
                Console.WriteLine($"{item.PersonName,-8} | Orders: {item.OrderCount,-2} | Total: {item.TotalAmount,6} | " +
                                  $"Min: {item.MinAmount,5} | Max: {item.MaxAmount,5} | Avg: {item.AvgAmount,6:F2}");
            }

            var avgOlder30Query = from p in people
                                  join o in orders on p.Id equals o.PersonId
                                  where p.Age > 30
                                  select o.Amount;

            var avgOlder30 = avgOlder30Query.Any() ? avgOlder30Query.Average() : 0;
            Console.WriteLine($"\nAverage order amount for people older than 30: {avgOlder30:F2}");

            // === Element Operators ===
            Console.WriteLine("\n=== Element Operators ===");

            DateTime targetDate = new DateTime(2025, 3, 5);
            var orderOnDate = orders.SingleOrDefault(o => o.OrderDate == targetDate);
            Console.WriteLine(orderOnDate != null
                ? $"Order on {targetDate.ToShortDateString()}: ID {orderOnDate.OrderId}, Amount {orderOnDate.Amount}"
                : $"No order found on {targetDate.ToShortDateString()}");

            var firstLargeOrder = orders.FirstOrDefault(o => o.Amount > 150);
            Console.WriteLine(firstLargeOrder != null
                ? $"First order > 150: ID {firstLargeOrder.OrderId}, Amount {firstLargeOrder.Amount}"
                : "No order found with amount > 150");

            // === Quantifier Operators ===
            Console.WriteLine("\n=== Quantifier Operators ===");

            bool allHaveOrders = people.All(p => orders.Any(o => o.PersonId == p.Id));
            bool anyLargeOrder = orders.Any(o => o.Amount > 250);

            Console.WriteLine($"All people have at least one order: {allHaveOrders}");
            Console.WriteLine($"Any order greater than 250: {anyLargeOrder}");

            // === Collection Conversion ===
            Console.WriteLine("\n=== Collection Conversion ===");

            var orderDict = orders
                .GroupBy(o => people.First(p => p.Id == o.PersonId).Name)
                .ToDictionary(g => g.Key, g => g.ToList());

            foreach (var order in orderDict)
            {
                Console.WriteLine($"{order.Key} has {order.Value.Count} order(s).");
            }

        }

    }
}
