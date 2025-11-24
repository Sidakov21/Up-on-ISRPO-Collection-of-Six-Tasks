//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Уп_по_ИСРПО_Сборник_Шести_Задач
//{
//    public class SportCustomer
//    {
//        public string FullName { get; set; }
//        public int Age { get; set; }
//        public string Product { get; set; }
//        public string Size { get; set; }
//        public decimal Price { get; set; }
//        public string PaymentMethod { get; set; }
//    }

//    public class Shop
//    {
//        private List<SportCustomer> customers = new List<SportCustomer>();

//        public void AddCustomer(string fullName, int age, string product, string size, decimal price, string paymentMethod)
//        {
//            customers.Add(new SportCustomer
//            {
//                FullName = fullName,
//                Age = age,
//                Product = product,
//                Size = size,
//                Price = price,
//                PaymentMethod = paymentMethod
//            });
//        }

//        public List<SportCustomer> FindByAge(int age)
//        {
//            return customers.Where(c => c.Age == age).ToList();
//        }

//        public List<SportCustomer> SortByPrice()
//        {
//            return customers.OrderBy(c => c.Price).ToList();
//        }

//        public void PrintAllCustomers()
//        {
//            foreach (var customer in customers)
//            {
//                Console.WriteLine($"ФИО: {customer.FullName}, Возраст: {customer.Age}, " +
//                                $"Товар: {customer.Product}, Размер: {customer.Size}, " +
//                                $"Цена: {customer.Price}, Способ оплаты: {customer.PaymentMethod}");
//            }
//        }
//    }

//    internal class Task3SportswearStore
//    {
//        static void Main(string[] args)
//        {
//            Shop shop = new Shop();

//            shop.AddCustomer("Иванов Иван Иванович", 25, "кроссовки", "42", 5000, "карта");
//            shop.AddCustomer("Петров Петр Петрович", 30, "футболка", "L", 1500, "наличные");
//            shop.AddCustomer("Сидорова Анна Сергеевна", 25, "шорты", "M", 2000, "карта");

//            Console.WriteLine("Все покупатели:");
//            shop.PrintAllCustomers();

//            Console.WriteLine("\nПокупатели возрастом 25 лет:");
//            var age25 = shop.FindByAge(25);
//            foreach (var customer in age25)
//            {
//                Console.WriteLine($"ФИО: {customer.FullName}, Товар: {customer.Product}");
//            }

//            Console.WriteLine("\nПокупатели отсортированные по цене:");
//            var sortedByPrice = shop.SortByPrice();
//            foreach (var customer in sortedByPrice)
//            {
//                Console.WriteLine($"ФИО: {customer.FullName}, Цена: {customer.Price}");
//            }
//        }
//    }
//}
