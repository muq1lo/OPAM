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
            return $"{Name} | Ціна: {Price} грн | Залишок: {Quantity} шт. ({rxStatus})";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            List<Medicine> inventory = new List<Medicine>
            {
                new Medicine("Парацетамол", 45.0, 20),
                new Medicine("Ібупрофен", 85.5, 15),
                new Medicine("Амоксицилін", 160.0, 10, requiresPrescription: true)
            };

            Console.WriteLine("=== Каталог аптеки ініціалізовано ===");
            foreach (var item in inventory)
            {
                Console.WriteLine(item);
            }
        }
    }
}