// Program.cs
using System;
using System.Collections.Generic;

namespace PharmacyApp
{
    class Medicine
    {
        public string Name { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }
        public bool RequiresPrescription { get; set; }

        public Medicine(string name, double price, int quantity, bool requiresPrescription = false)
        {
            Name = name;
            Price = price;
            Quantity = quantity;
            RequiresPrescription = requiresPrescription;
        }

        public override string ToString()
        {
            string rxStatus = RequiresPrescription ? "За рецептом" : "Без рецепта";
            return $"{Name,-15} | Ціна: {Price,6:F2} грн | Залишок: {Quantity,3} шт. | {rxStatus}";
        }
    }

    class Pharmacy
    {
        public string Title { get; set; }
        public List<Medicine> Inventory { get; set; }
        public double Revenue { get; private set; }

        public Pharmacy(string title)
        {
            Title = title;
            Inventory = new List<Medicine>();
            Revenue = 0.0;
        }

        public Medicine? FindMedicine(string searchName)
        {
            foreach (var item in Inventory)
            {
                if (item.Name.Equals(searchName, StringComparison.OrdinalIgnoreCase))
                {
                    return item;
                }
            }
            return null;
        }

        public void AddMedicine(string name, double price, int quantity, bool requiresPrescription = false)
        {
            Medicine? existing = FindMedicine(name);
            if (existing != null)
            {
                existing.Quantity += quantity;
                existing.Price = price;
                Console.WriteLine($"Оновлено запаси '{existing.Name}'. Новий залишок: {existing.Quantity} шт.");
            }
            else
            {
                Inventory.Add(new Medicine(name, price, quantity, requiresPrescription));
                Console.WriteLine($"Додано новий препарат: '{name}'.");
            }
        }

        public void ShowInventory()
        {
            Console.WriteLine($"\n=== Аптека «{Title}» — Каталог ===");
            if (Inventory.Count == 0)
            {
                Console.WriteLine("Склад порожній.");
                return;
            }
            foreach (var item in Inventory)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine($"Поточна каса: {Revenue:F2} грн");
        }

        public void SellMedicine(string name, int amount, bool hasPrescription = false)
        {
            Medicine? med = FindMedicine(name);
            if (med == null)
            {
                Console.WriteLine($"Помилка: '{name}' не знайдено.");
                return;
            }

            if (amount <= 0)
            {
                Console.WriteLine("Помилка: кількість має бути більшою за нуль.");
                return;
            }

            if (med.RequiresPrescription && !hasPrescription)
            {
                Console.WriteLine($"Відмова: '{med.Name}' відпускається тільки за рецептом!");
                return;
            }

            if (med.Quantity < amount)
            {
                Console.WriteLine($"Недостатньо товару. Доступно: {med.Quantity} шт.");
                return;
            }

            med.Quantity -= amount;
            double totalCost = med.Price * amount;
            Revenue += totalCost;
            Console.WriteLine($"Чек: {med.Name} x{amount} = {totalCost:F2} грн. Дякуємо за покупку!");
        }
    }

    class Program
    {
        static bool ParseYesNo(string input)
        {
            string normalized = input.Trim().ToLower();
            return normalized == "т" || normalized == "так" || normalized == "y" || normalized == "yes";
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Pharmacy pharmacy = new Pharmacy("Здоров'я Плюс");
            pharmacy.AddMedicine("Парацетамол", 45.0, 20);
            pharmacy.AddMedicine("Ібупрофен", 85.5, 15);
            pharmacy.AddMedicine("Амоксицилін", 160.0, 10, requiresPrescription: true);
            pharmacy.AddMedicine("Вітамін C", 120.0, 30);

            while (true)
            {
                Console.WriteLine("\n--- МЕНЮ ---");
                Console.WriteLine("1. Показати каталог та касу");
                Console.WriteLine("2. Знайти препарат");
                Console.WriteLine("3. Продати препарат");
                Console.WriteLine("4. Додати/поповнити препарат на склад");
                Console.WriteLine("0. Вихід");
                Console.Write("Оберіть дію: ");

                string choice = (Console.ReadLine() ?? "").Trim();

                switch (choice)
                {
                    case "1":
                        pharmacy.ShowInventory();
                        break;

                    case "2":
                        Console.Write("Назва препарату: ");
                        string searchName = (Console.ReadLine() ?? "").Trim();
                        Medicine? med = pharmacy.FindMedicine(searchName);
                        Console.WriteLine(med != null ? med.ToString() : "Препарат не знайдено.");
                        break;

                    case "3":
                        Console.Write("Назва препарату: ");
                        string sellName = (Console.ReadLine() ?? "").Trim();
                        Console.Write("Кількість: ");
                        if (!int.TryParse(Console.ReadLine(), out int amount))
                        {
                            Console.WriteLine("Введіть коректне число.");
                            break;
                        }
                        Console.Write("Чи є у клієнта рецепт? (т/н): ");
                        bool hasRx = ParseYesNo(Console.ReadLine() ?? "");
                        pharmacy.SellMedicine(sellName, amount, hasRx);
                        break;

                    case "4":
                        Console.Write("Назва препарату: ");
                        string addName = (Console.ReadLine() ?? "").Trim();
                        Console.Write("Ціна за одиницю (грн): ");
                        if (!double.TryParse(Console.ReadLine(), out double price))
                        {
                            Console.WriteLine("Некоректна ціна.");
                            break;
                        }
                        Console.Write("Кількість упаковок: ");
                        if (!int.TryParse(Console.ReadLine(), out int qty))
                        {
                            Console.WriteLine("Некоректна кількість.");
                            break;
                        }
                        Console.Write("Потрібен рецепт? (т/н): ");
                        bool reqRx = ParseYesNo(Console.ReadLine() ?? "");
                        pharmacy.AddMedicine(addName, price, qty, reqRx);
                        break;

                    case "0":
                        Console.WriteLine("Роботу завершено.");
                        return;

                    default:
                        Console.WriteLine("Невірний вибір. Спробуйте ще раз.");
                        break;
                }
            }
        }
    }
}