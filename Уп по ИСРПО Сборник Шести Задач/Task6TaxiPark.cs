using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Уп_по_ИСРПО_Сборник_Шести_Задач
{
    internal class Task6TaxiPark
    {
        public class TaxiCar
        {
            public string Brand { get; set; }
            public string Model { get; set; }
            public int Year { get; set; }
            public int Mileage { get; set; }
            public string Status { get; set; } = "в работе";
            public string Driver { get; set; }

            public void PrintInfo()
            {
                Console.WriteLine($"Марка: {Brand}, Модель: {Model}, Год: {Year}, " +
                                 $"Пробег: {Mileage}, Состояние: {Status}, Водитель: {Driver}");
            }

            public void SetStatus(string status)
            {
                Status = status;
            }

            public void UpdateMileage(int newMileage)
            {
                Mileage = newMileage;
            }
        }

        public class TaxiPark
        {
            private List<TaxiCar> cars = new List<TaxiCar>();

            public void AddCar(string brand, string model, int year, int mileage, string driver)
            {
                cars.Add(new TaxiCar
                {
                    Brand = brand,
                    Model = model,
                    Year = year,
                    Mileage = mileage,
                    Driver = driver
                });
            }

            public void PrintAllCars()
            {
                for (int i = 0; i < cars.Count; i++)
                {
                    cars[i].PrintInfo();
                }
            }

            public TaxiCar FindByDriver(string driver)
            {
                for (int i = 0; i < cars.Count; i++)
                {
                    if (cars[i].Driver == driver)
                    {
                        return cars[i];
                    }
                }
                return null;
            }
        }

        static void Main(string[] args)
        {
            TaxiPark park = new TaxiPark();

            park.AddCar("Toyota", "Camry", 2020, 50000, "Иванов И.И.");
            park.AddCar("Hyundai", "Solaris", 2021, 30000, "Петров П.П.");
            park.AddCar("Kia", "Rio", 2019, 70000, "Сидоров С.С.");

            Console.WriteLine("Все автомобили таксопарка:");
            park.PrintAllCars();

            Console.WriteLine("\nПоиск автомобиля по водителю 'Петров П.П.':");
            var car = park.FindByDriver("Петров П.П.");
            if (car != null)
            {
                car.PrintInfo();
            }

            Console.WriteLine("\nУстанавливаем состояние 'на ремонте' для Kia Rio:");
            var kia = park.FindByDriver("Сидоров С.С.");
            if (kia != null)
            {
                kia.SetStatus("на ремонте");
            }

            Console.WriteLine("\nОбновляем пробег Toyota Camry:");
            var toyota = park.FindByDriver("Иванов И.И.");
            if (toyota != null)
            {
                toyota.UpdateMileage(52000);
            }

            Console.WriteLine("\nВсе автомобили после изменений:");
            park.PrintAllCars();
        }
    }
}
