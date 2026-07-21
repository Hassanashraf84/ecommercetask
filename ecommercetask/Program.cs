using ecommercetask.data;
using Microsoft.EntityFrameworkCore;

namespace ecommercetask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            AppDBcontext dBcontext = new AppDBcontext();
            var categories = dBcontext.Categories
                        .Include(c => c.Products)
                        .ToList();

            foreach (var category in categories)
            {
                Console.WriteLine($"Category: {category.Name}");

                foreach (var product in category.Products)
                {
                    Console.WriteLine($"   Product: {product.Name}");
                }
            }

            var customers = dBcontext.Customers
                       .Include(c => c.ShippingAddress)
                       .ToList();

            foreach (var customer in customers)
            {
                Console.WriteLine($"Customer: {customer.Name}");
                Console.WriteLine($"City: {customer.ShippingAddress.City}");
                Console.WriteLine($"Street: {customer.ShippingAddress.Street}");
            }

            var orders = dBcontext.Orders
                    .Include(o => o.Customer)
                    .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                    .ToList();

            foreach (var order in orders)
            {
                Console.WriteLine($"Order #{order.Id}");
                Console.WriteLine($"Customer: {order.Customer.Name}");

                foreach (var item in order.OrderItems)
                {
                    Console.WriteLine($"{item.Product.Name} - Qty: {item.Quantity}");
                }
            }


            foreach (var order in orders)
            {
                decimal total = order.OrderItems.Sum(i => i.Product.Price * i.Quantity);

                Console.WriteLine($"Order #{order.Id}");
                Console.WriteLine($"Total = {total}");
            }


        }
    }
}
