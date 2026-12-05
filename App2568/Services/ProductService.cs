using App2568.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace App2568.Services
{
    public class ProductService : IProductService
    {
        public Random Rnd;
        public List<Product> Products;
        public List<Customer> Customers = new();

        public ProductService()
        {
            Rnd = new Random();
            Products = new List<Product>();
        }

        public void Display()
        {
            Console.WriteLine(new string('-', 95));

            Console.WriteLine(
                $"{"ID",-6}" +
                $"{"Name",-15}" +
                $"{"Category",-12}" +
                $"{"Province",-15}" +
                $"{"Producer",-10}" +
                $"{"Cost",10}" +
                $"{"Stock",8}" +
                $"{"Price",10}"
            );

            Console.WriteLine(new string('-', 95));

            foreach (var p in Products)
            {
                Console.WriteLine(
                    $"{p.Id,-6}" +
                    $"{p.Name,-15}" +
                    $"{p.Category,-12}" +
                    $"{p.Province,-15}" +
                    $"{p.Producer,-10}" +
                    $"{p.Cost,10:F2}" +
                    $"{p.Stock,8}" +
                    $"{p.Cost * 1.07,10:F2}"
                );
            }

            Console.WriteLine(new string('-', 95));
            Console.WriteLine($"Total Products: {Products.Count}");
        }

        public void Mock()
        {
            Products.Clear();

            var number = Rnd.Next(10, 21);
            var categories = Enum.GetValues<ProductCategory>();
            var provinces = Enum.GetValues<Province>();

            for (int i = 1; i <= number; i++)
            {
                var id = $"P{i:D2}";
                var province = provinces[Rnd.Next(provinces.Length)];

                Products.Add(new Product
                {
                    Id = id,
                    Name = $"Product-{id}",
                    Category = categories[Rnd.Next(categories.Length)],
                    Province = province,
                    Producer = $"{(province.ToString().ToUpper()[0])}{Rnd.Next(100000):D5}",
                    Cost = Rnd.Next(10,100) + Rnd.NextDouble(),
                    Stock = Rnd.Next(10, 100)
                });
            }
        }

        public void Create()
        {
            Console.WriteLine("===== CREATE PRODUCT =====");

            Console.Write("Product ID: ");
            var id = Console.ReadLine()!.Trim().ToUpper();

            // ตรวจสอบรหัสสินค้าซ้ำ
            if (Products.Exists(p => p.Id == id))
            {
                Console.WriteLine("Product ID already exists.");
                return;
            }

            // แสดงประเภทสินค้า
            var categories = Enum.GetValues<ProductCategory>();

            for (int i = 0; i < categories.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {categories[i]}");
            }

            Console.Write("Select Category: ");
            var category = categories[int.Parse(Console.ReadLine()!) - 1];

            // แสดงจังหวัด
            var provinces = Enum.GetValues<Province>();

            for (int i = 0; i < provinces.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {provinces[i]}");
            }

            Console.Write("Select Province: ");
            var province = provinces[int.Parse(Console.ReadLine()!) - 1];

            Console.Write("Producer: ");
            var producer = Console.ReadLine()!.ToUpper();

            Console.Write("Cost: ");
            var cost = double.Parse(Console.ReadLine()!);

            Console.Write("Stock: ");
            var stock = int.Parse(Console.ReadLine()!);

            Products.Add(new Product
            {
                Id = id,
                Name = $"Product-{id}",
                Category = category,
                Province = province,
                Producer = producer,
                Cost = cost,
                Stock = stock
            });

            Console.WriteLine("Create product successfully.");
        }

        public void Edit()
        {
            Console.WriteLine("===== EDIT PRODUCT =====");

            Console.Write("Product ID: ");
            var id = Console.ReadLine()!.Trim().ToUpper();

            var product = Products.Find(p => p.Id == id);

            if (product == null)
            {
                Console.WriteLine("Product not found.");
                return;
            }

            // แก้ไขประเภทสินค้า
            var categories = Enum.GetValues<ProductCategory>();

            for (int i = 0; i < categories.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {categories[i]}");
            }

            Console.Write($"Select Category ({product.Category}): ");
            product.Category = categories[int.Parse(Console.ReadLine()!) - 1];

            // แก้ไขจังหวัด
            var provinces = Enum.GetValues<Province>();

            for (int i = 0; i < provinces.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {provinces[i]}");
            }

            Console.Write($"Select Province ({product.Province}): ");
            product.Province = provinces[int.Parse(Console.ReadLine()!) - 1];

            Console.Write($"Producer ({product.Producer}): ");
            product.Producer = Console.ReadLine()!.ToUpper();

            Console.Write($"Cost ({product.Cost:F2}): ");
            product.Cost = double.Parse(Console.ReadLine()!);

            Console.Write($"Stock ({product.Stock}): ");
            product.Stock = int.Parse(Console.ReadLine()!);

            Console.WriteLine("Edit product successfully.");
        }


        public void Delete()
        {
            Console.WriteLine("===== DELETE PRODUCT =====");

            Console.Write("Product ID: ");
            var id = Console.ReadLine()!.Trim().ToUpper();

            var product = Products.Find(p => p.Id == id);

            if (product == null)
            {
                Console.WriteLine("Product not found.");
                return;
            }

            Console.Write($"Delete {product.Name}? (y/n): ");
            var confirm = Console.ReadLine()!.Trim().ToLower();

            if (confirm == "y")
            {
                Products.Remove(product);
                Console.WriteLine("Delete product successfully.");
            }
            else
            {
                Console.WriteLine("Delete cancelled.");
            }
        }

        public void ShoppingCart()
        {
            Customers.Clear();
            var number = Rnd.Next(1, 6);

            var days = Enum.GetValues<Day>();
            var payments = Enum.GetValues<PaymentType>();

            for (int i = 1; i <= number; i++)
            {
                // เลือกเฉพาะสินค้าที่มีสต็อก
                var available = Products
                    .Where(p => p.Stock > 0)
                    .ToList();

                var customer = new Customer
                {
                    Id = $"C{i:D2}",
                    Payment = payments[Rnd.Next(payments.Length)]
                };

                var day = days[Rnd.Next(days.Length)];

                // สุ่มสินค้า 3-5 รายการ ไม่ซ้ำกัน
                var products = available
                    .OrderBy(p => Rnd.Next())
                    .Take(Rnd.Next(3, 6))
                    .ToList();

                foreach (var p in products)
                {
                    var quantity = Rnd.Next(1, p.Stock+1);
                    

                    customer.Items.Add(new CartItem
                    {
                        ProductId = p.Id,
                        ProductName = p.Name,
                        Price = Math.Round(p.Price, 2),
                        Quantity = quantity,
                        Day = day
                    });

                    // ตัดสต็อกสินค้า
                    p.Stock -= quantity;
                }

                Customers.Add(customer);

                // แสดงรายการซื้อของลูกค้าทีละคน
                Console.WriteLine();
                DisplayCart(customer);

                //Console.WriteLine("\nPress any key to continue...");
                //Console.ReadKey();
            }
        }

        public void DisplayCart(Customer customer)
        {
           // Console.Clear();

            Console.WriteLine($"Customer: {customer.Id}");
            Console.WriteLine($"Payment: {customer.Payment}");

            Console.WriteLine(new string('-', 66));

            Console.WriteLine(
                $"{"ID",-6}" +
                $"{"Name",-15}" +
                $"{"Price",10}" +
                $"{"Quantity",10}" +
                $"{"Total",12}" +
                $"{"Day",8}"
            );

            Console.WriteLine(new string('-', 66));

            foreach (var item in customer.Items)
            {
                Console.WriteLine(
                    $"{item.ProductId,-6}" +
                    $"{item.ProductName,-15}" +
                    $"{item.Price,10:F2}" +
                    $"{item.Quantity,10}" +
                    $"{item.Total,12:F2}" +
                    $"{item.Day,8}"
                );
            }

            Console.WriteLine(new string('-', 66));

            Console.WriteLine(
                $"{"Total",-31}" +
                $"{customer.Quantity,10}" +
                $"{customer.Total,12:F2}"
            );

            Console.WriteLine(new string('-', 66));

            Console.WriteLine($"Total    : {customer.Total:F2}");
            Console.WriteLine($"Discount : {customer.Discount:F2}");
            Console.WriteLine($"Payment  : {customer.NetTotal:F2}");
        }
    }
}
