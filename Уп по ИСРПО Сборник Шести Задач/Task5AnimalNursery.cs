//using System;
//using System.Collections.Generic;
//using System.Diagnostics;
//using System.Linq;
//using System.Net.WebSockets;
//using System.Text;
//using System.Threading.Tasks;

//namespace Уп_по_ИСРПО_Сборник_Шести_Задач
//{
//    internal class Task5AnimalNursery
//    {
//        public class ShelterAnimal
//        {
//            public string Name { get; set; }
//            public string AnimalType { get; set; }
//            public int Age { get; set; }
//            public bool HasVaccinations { get; set; }
//            public DateTime AdmissionDate { get; set; }
//            public string Status { get; set; } = "в приюте";

//            public void PrintInfo()
//            {
//                Console.WriteLine($"Название: {Name},\nВид: {AnimalType},\n" +
//                 $"Возраст: {Age},\nНаличие прививок: {HasVaccinations},\n" +
//                 $"Дата поступления в приют: {AdmissionDate}\nСтатус: {Status}\n");
//            }
//        }

//        public class AnimalShelter()
//        {
//            public List<ShelterAnimal> animals = new List<ShelterAnimal>();

//            public void AddAnimals(string name, string animalType, int age, bool hasVaccinations, DateTime admissionDate)
//            {
//                animals.Add(new ShelterAnimal
//                {
//                    Name = name,
//                    AnimalType = animalType,
//                    Age = age,
//                    HasVaccinations = hasVaccinations,
//                    AdmissionDate = admissionDate
//                });
//            }

//            public List<ShelterAnimal> GetAnimalsWithoutVaccinations()
//            {
//                List<ShelterAnimal> result = new List<ShelterAnimal>();
//                for (int i = 0; i < animals.Count; i++)
//                {
//                    if (!animals[i].HasVaccinations)
//                    {
//                        result.Add(animals[i]);
//                    }
//                }
//                return result;
//            }

//            public ShelterAnimal FindByName(string name)
//            {
//                return animals.FirstOrDefault(i =>  i.Name == name);
//            }

//            public void MarkAsAdopted(string name)
//            {
//                for (int i = 0; i < animals.Count; i++)
//                {
//                    if (animals[i].Name == name)
//                    {
//                        animals[i].Status = "забрали домой";
//                        break;
//                    }
//                }
//            }

//            public void PrintAllInfo()
//            {
//                foreach (var animal in animals)
//                {
//                    animal.PrintInfo();
//                }
//            }
//        }
//        static void Main(string[] args)
//        {
//            AnimalShelter shelter = new AnimalShelter();

//            shelter.AddAnimals("Барсик", "кот", 2, true, new DateTime(2024, 1, 15));
//            shelter.AddAnimals("Шарик", "собака", 4, false, new DateTime(2024, 2, 10));
//            shelter.AddAnimals("Мурка", "кот", 1, false, new DateTime(2024, 3, 5));

//            Console.WriteLine("Все животные в приюте");
//            shelter.PrintAllInfo();

//            Console.WriteLine("Животные без прививок:");
//            var unvaccinated = shelter.GetAnimalsWithoutVaccinations();
//            for (int i = 0; i < unvaccinated.Count; i++)
//            {
//                Console.WriteLine($"{unvaccinated[i].Name} - {unvaccinated[i].AnimalType}");
//            }

//            Console.WriteLine("\nПоиск животного 'Барсик':");
//            var barsik = shelter.FindByName("Барсик");
//            if (barsik != null)
//            {
//                Console.WriteLine($"Найден: {barsik.Name}, {barsik.AnimalType}, Возраст: {barsik.Age}");
//            }

//            Console.WriteLine("\nОтмечаем Шарика как забранного домой:");
//            shelter.MarkAsAdopted("Шарик");

//            var sharik = shelter.FindByName("Шарик");
//            if (sharik != null)
//            {
//                Console.WriteLine($"Статус Шарика: {sharik.Status}");
//            }

//            Console.WriteLine("\nВсе животные после изменений:");
//            shelter.PrintAllInfo();
//        }
//    }
//}
