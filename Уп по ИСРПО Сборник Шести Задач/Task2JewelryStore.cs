//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Уп_по_ИСРПО_Сборник_Шести_Задач
//{
//    public class JewelryCustomer
//    {
//        public string FullName { get; set; }
//        public string PhoneNumber { get; set; }
//        public string JewelryType { get; set; }
//        public string Material { get; set; }
//        public decimal Price { get; set; }
//        public decimal DiscountPercent { get; set; }

//        public JewelryCustomer(string fullName, string phoneNumber, string jewelryType, string material, decimal price, decimal discountPercent)
//        {
//            FullName = fullName;
//            PhoneNumber = phoneNumber;
//            JewelryType = jewelryType;
//            Material = material;
//            Price = price;
//            DiscountPercent = discountPercent;
//        }

//        public decimal CalculateFinalPrice()
//        {
//            decimal discountAmount = Price * (DiscountPercent / 100);
//            return Price - discountAmount;
//        }

//        public void DisplayCustomerInfo()
//        {
//            Console.WriteLine($"ФИО: {FullName}");
//            Console.WriteLine($"Телефон: {PhoneNumber}");
//            Console.WriteLine($"Тип украшения: {JewelryType}");
//            Console.WriteLine($"Материал: {Material}");
//            Console.WriteLine($"Цена: {Price:C}");
//            Console.WriteLine($"Скидка: {DiscountPercent}%");
//            Console.WriteLine($"Итоговая стоимость: {CalculateFinalPrice():C}");
//            Console.WriteLine(new string('-', 40));
//        }
//    }

//    // Класс для управления покупателями
//    public class JewelryStore
//    {
//        private List<JewelryCustomer> customers;

//        public JewelryStore()
//        {
//            customers = new List<JewelryCustomer>();
//        }

//        public void AddCustomer(JewelryCustomer customer)
//        {
//            customers.Add(customer);
//            Console.WriteLine($"Покупатель {customer.FullName} добавлен в базу!");
//        }

//        public void DisplayAllCustomers()
//        {
//            if (customers.Count == 0)
//            {
//                Console.WriteLine("Покупатели не найдены.");
//                return;
//            }

//            Console.WriteLine("СПИСОК ПОКУПАТЕЛЕЙ:");
//            Console.WriteLine(new string('=', 40));

//            for (int i = 0; i < customers.Count; i++)
//            {
//                Console.WriteLine($"Покупатель #{i + 1}:");
//                customers[i].DisplayCustomerInfo();
//            }
//        }

//        public List<JewelryCustomer> FindByPhoneNumber(string phoneNumber)
//        {
//            return customers.Where(c => c.PhoneNumber == phoneNumber).ToList();
//        }

 
//        public decimal CalculateTotalProfit()
//        {
//            return customers.Sum(c => c.CalculateFinalPrice());
//        }

//        public int GetCustomersCount()
//        {
//            return customers.Count;
//        }
//    }

//    internal class Task2Jewelry_store
//    {
//        static void Main(string[] args)
//        {
//            JewelryStore store = new JewelryStore();

//            // Добавление тестовых данных
//            store.AddCustomer(new JewelryCustomer("Иванова Анна Сергеевна", "+7-911-123-45-67",
//                "Кольцо", "Золото", 25000, 10));

//            store.AddCustomer(new JewelryCustomer("Петров Дмитрий Игоревич", "+7-912-345-67-89",
//                "Серьги", "Серебро", 15000, 5));

//            store.AddCustomer(new JewelryCustomer("Сидорова Мария Владимировна", "+7-913-456-78-90",
//                "Браслет", "Платина", 50000, 15));

//            Console.WriteLine();

//            // Вывод всех покупателей
//            store.DisplayAllCustomers();

//            // Поиск по номеру телефона
//            Console.WriteLine("ПОИСК ПО ТЕЛЕФОНУ:");
//            string searchPhone = "+7-912-345-67-89";
//            var foundCustomers = store.FindByPhoneNumber(searchPhone);

//            if (foundCustomers.Count > 0)
//            {
//                Console.WriteLine($"Найдены покупатели с телефоном {searchPhone}:");
//                foreach (var customer in foundCustomers)
//                {
//                    customer.DisplayCustomerInfo();
//                }
//            }
//            else
//            {
//                Console.WriteLine($"Покупатели с телефоном {searchPhone} не найдены.");
//            }

//            // Общая прибыль
//            Console.WriteLine("ФИНАНСОВАЯ ОТЧЕТНОСТЬ:");
//            Console.WriteLine($"Общее количество покупателей: {store.GetCustomersCount()}");
//            Console.WriteLine($"Общая прибыль магазина: {store.CalculateTotalProfit():C}");
//        }
//    }
//}
