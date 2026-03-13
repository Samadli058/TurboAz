using System;
using System.Linq;
using TurboAz.DataAccess;
using TurboAz.Entities;

namespace TurboAz
{
    class Program
    {
        static void Main()
        {
            CarRepository repo = new CarRepository();

            while (true)
            {
                Console.WriteLine("-------------------------");
                Console.WriteLine("       TURBO.AZ ");
                Console.WriteLine("-------------------------");
                Console.WriteLine("1. Elanlari gor");
                Console.WriteLine("2. Yeni elan+");
                Console.WriteLine("3. Elani sil");
                Console.WriteLine("4. Elani yenile");
                Console.WriteLine("5. Cixis");
                Console.Write("\nSeciminiz: ");

                string choice = Console.ReadLine()!;

                if (choice == "5") break;
                else if (choice == "1") ShowFilteredCars(repo);
                else if (choice == "2") AddNewCar(repo);
                else if (choice == "3") DeleteCar(repo);
                else if (choice == "4") UpdateCar(repo);
                else Console.WriteLine("Yanlis secim.");
            }
        }

        static void ShowFilteredCars(CarRepository repo)
        {
            Console.Write("\nMarka/Model axtarisi: ");
            string search = Console.ReadLine()!;

            Console.Write("1-Yeni, 2-Islenmis, Enter-Hamisi: ");
            string vInput = Console.ReadLine()!;
            bool? isNew = vInput == "1" ? true : (vInput == "2" ? false : null);

            Console.Write("Minimum qiymet (AZN): ");
            decimal minPrice = 0;
            decimal.TryParse(Console.ReadLine(), out minPrice);

            Console.Write("Maksimum qiymet (AZN): ");
            decimal maxPrice = 0;
            decimal.TryParse(Console.ReadLine(), out maxPrice);

            var cars = repo.GetFiltered(
                search: string.IsNullOrWhiteSpace(search) ? null : search,
                isNew: isNew,
                minPrice: minPrice > 0 ? minPrice : null,
                maxPrice: maxPrice > 0 ? maxPrice : null
            );

            Console.WriteLine("\nID | Marka & Model | Reng | Qiymet | Satici | Telefon");
            Console.WriteLine("---------------------------------------------------------");
            if (cars.Count == 0) Console.WriteLine("Hec bir elan tapilmadi.");
            else
            {
                foreach (var c in cars)
                {
                    Console.WriteLine($"{c.Id} | {c.Brand.Name} {c.Model} | {c.Color.Name} | {c.Qiymet} AZN | {c.User.FullName} | {c.User.Phone}");
                }
            }
        }

        static void AddNewCar(CarRepository repo)
        {
            try
            {
                Car car = new Car();

                Console.Write("Adiniz ve Soyadiniz: ");
                string fullName = Console.ReadLine()!;
                Console.Write("Telefon nomreniz: ");
                string phone = Console.ReadLine()!;
                car.User = repo.GetOrCreateUser(fullName, phone);

                Console.Write("Marka: ");
                string brandName = Console.ReadLine()!;
                car.Brand = repo.GetOrCreateBrand(brandName);

                Console.Write("Model: ");
                car.Model = Console.ReadLine()!;

                Console.Write("Reng: ");
                string colorName = Console.ReadLine()!;
                car.Color = repo.GetOrCreateColor(colorName);

                Console.Write("Masin yenidir? (y/n): ");
                string isNewInput = Console.ReadLine()!.ToLower();
                car.IsNew = (isNewInput == "y");

                if (car.IsNew) car.Yurush = 0;
                else
                {
                    int yurush;
                    Console.Write("Yurus (km): ");
                    while (!int.TryParse(Console.ReadLine(), out yurush))
                        Console.Write("Duzgun Yurus daxil edin: ");
                    car.Yurush = yurush;
                }

                decimal qiymet;
                Console.Write("Qiymet (AZN): ");
                while (!decimal.TryParse(Console.ReadLine(), out qiymet))
                    Console.Write("Duzgun qiymet daxil edin: ");
                car.Qiymet = qiymet;

                Console.Write("Ban novu: ");
                car.BanNovu = Console.ReadLine()!;

                Console.Write("Yanacaq tipi: ");
                car.YanacaqTipi = Console.ReadLine()!;

                int buraxilish;
                Console.Write("Buraxilis ili: ");
                while (!int.TryParse(Console.ReadLine(), out buraxilish))
                    Console.Write("Duzgun il daxil edin: ");
                car.BuraxilishIli = buraxilish;

                repo.Add(car);
                Console.WriteLine("Elan yaradildi");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Xeta: {ex.Message}");
            }
        }

        static void DeleteCar(CarRepository repo)
        {
            Console.Write("Silmek istediyiniz elan nomresi: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                repo.Delete(id);
                Console.WriteLine("Elan silindi.");
            }
            else Console.WriteLine("Sehv elan nomresi daxil edildi.");
        }

        static void UpdateCar(CarRepository repo)
        {
            Console.Write("Yenilemek istediyiniz elan nomresi: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var car = repo.GetFiltered().FirstOrDefault(c => c.Id == id);
                if (car == null) { Console.WriteLine("Bele elan nomresi tapilmadi."); return; }

                Console.Write("Yeni Qiymet (Enter-deyismir): ");
                string newPriceInput = Console.ReadLine()!;
                if (decimal.TryParse(newPriceInput, out decimal newPrice))
                    car.Qiymet = newPrice;

                Console.Write("Yeni Reng (Enter-deyismir): ");
                string newColor = Console.ReadLine()!;
                if (!string.IsNullOrWhiteSpace(newColor))
                    car.Color = repo.GetOrCreateColor(newColor);
 
                repo.Update(car);
                Console.WriteLine("Elan yenilendi.");
            }
        }
    }
}