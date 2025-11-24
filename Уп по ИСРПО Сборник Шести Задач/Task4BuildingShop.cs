//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Уп_по_ИСРПО_Сборник_Шести_Задач
//{
//    public class BuildingItem
//    {
//        public string Name { get; set; }
//        public string Category { get; set; }
//        public int Price { get; set; }
//        public int Quantity { get; set; }
//        public int MinStock { get; set; }

//        public void PrintInfo()
//        {
//            Console.WriteLine($"Название: {Name},\nКатегория: {Category},\n" +
//                 $"Цена: {Price},\nКоличество: {Quantity},\n" +
//                 $"Мин. остаток: {MinStock}\n");
//        }

//        public void ReduceQuantity( int amount)
//        {
//            Quantity -= amount;
//        }

//        public void CheckStock()
//        {
//            if (Quantity < MinStock)
//            {
//                Console.WriteLine($"Внимание! Товар '{Name}' осталось мало: {Quantity} шт.");
//            }
//        }
//    }

//    public class BuildingStore
//    {
//        public List<BuildingItem> items = new List<BuildingItem>();

//        public void AddItem(string name, string category, int price, int quantity, int minStock)
//        {
//            items.Add(new BuildingItem
//            {
//                Name = name,
//                Category = category,
//                Price = price,
//                Quantity = quantity,
//                MinStock = minStock
//            });
//        }

//        public void RemoveItem(string name)
//        {
//            var item = items.FirstOrDefault(i => i.Name == name);
//            if (item != null)
//            {
//                items.Remove(item);
//            }
//        }

//        public void ViewItem()
//        {
//            for (int i = 0; i < items.Count; i++)
//            {
//                items[i].PrintInfo();
//            }
//        }

//        public BuildingItem FindByName(string name)
//        {
//            return items.FirstOrDefault(i => i.Name == name);
//        }
//    }

//    internal class Task4BuildingShop
//    {
//        static void Main(string[] args)
//        {
//            BuildingStore store = new BuildingStore();

//            store.AddItem("Молоток", "инструмент", 500, 10, 5);
//            store.AddItem("Краска", "отделка", 1200, 7, 4);
//            store.AddItem("Унитаз", "сантехника", 7500, 8, 3);

//            Console.WriteLine("Все товары:");
//            store.ViewItem();

//            Console.WriteLine("Введите название товара, чтобы найти");
//            string poisk = Console.ReadLine();
//            Console.WriteLine($"\nПоиск товара {poisk}:");
//            var paint = store.FindByName(poisk);
//            if (paint != null)
//            {
//                paint.PrintInfo();
//            }

//            Console.WriteLine("\nУменьшаем количество краски на 4:");
//            paint?.ReduceQuantity(4);
//            paint.CheckStock();

//            Console.WriteLine("\nУдаляем молоток:");
//            store.RemoveItem("Молоток");

//            Console.WriteLine("\nВсе товары после изменений:");
//            store.ViewItem();
//        }
//    }
//}
