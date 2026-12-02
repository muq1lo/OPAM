using System;

class Program
{
    const int Capacity = 100;
    static int[] medIds = new int[Capacity];
    static string[] medNames = new string[Capacity];
    static int[] medCategoryIds = new int[Capacity];
    static int[] medQuantities = new int[Capacity];
    static int[] medCosts = new int[Capacity];
    static DateTime[] medDates = new DateTime[Capacity];
    static int medCount = 0;
    static int nextMedId = 1;

    const int CatCapacity = 20;
    static int[] catIds = new int[CatCapacity];
    static string[] catNames = new string[CatCapacity];
    static bool[] catActive = new bool[CatCapacity];
    static int catCount = 0;
    static int nextCatId = 1;

    static string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
                return input.Trim();
            Console.WriteLine("Поле не може бути порожнім.");
        }
    }

    static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int val) && val >= min && val <= max)
                return val;
            Console.WriteLine($"Введіть ціле число в межах від {min} до {max}.");
        }
    }

    static int CategoryIndexById(int id)
    {
        for (int i = 0; i < catCount; i++)
        {
            if (catIds[i] == id)
                return i;
        }
        return -1;
    }

    static string CategoryName(int id)
    {
        int idx = CategoryIndexById(id);
        if (idx >= 0)
            return catNames[idx];
        return "(невідома)";
    }

    static void AddCategory()
    {
        if (catCount >= CatCapacity)
        {
            Console.WriteLine("Довідник категорій заповнений.");
            return;
        }

        string name = ReadText("Назва категорії: ");
        for (int i = 0; i < catCount; i++)
        {
            if (catNames[i].ToLower() == name.ToLower())
            {
                Console.WriteLine("Така категорія вже є в довіднику.");
                return;
            }
        }

        catIds[catCount] = nextCatId;
        catNames[catCount] = name;
        catActive[catCount] = true;
        catCount++;
        nextCatId++;
        Console.WriteLine("Категорію додано.");
    }

    static void ShowCategories()
    {
        Console.WriteLine("\n=== Довідник категорій ===");
        if (catCount == 0)
        {
            Console.WriteLine("Довідник порожній.");
            return;
        }

        for (int i = 0; i < catCount; i++)
        {
            string status = catActive[i] ? "[Активна]" : "[Вимкнена]";
            Console.WriteLine($"{i + 1}. ID={catIds[i]} | {catNames[i]} | {status}");
        }
    }

    static void DeactivateCategory()
    {
        if (catCount == 0)
        {
            Console.WriteLine("Довідник порожній.");
            return;
        }

        ShowCategories();
        int num = ReadInt("Оберіть номер позиції для вимкнення (0 — скасувати): ", 0, catCount);
        if (num == 0)
            return;

        int idx = num - 1;
        if (!catActive[idx])
        {
            Console.WriteLine("Ця категорія вже вимкнена.");
            return;
        }

        catActive[idx] = false;
        Console.WriteLine($"Категорію «{catNames[idx]}» вимкнено. Старі записи збережуть назву, нові її не отримають.");
    }

    static void SeedInitialData()
    {
        catIds[0] = 1; catNames[0] = "Знеболювальні"; catActive[0] = true;
        catIds[1] = 2; catNames[1] = "Антибіотики"; catActive[1] = true;
        catIds[2] = 3; catNames[2] = "Вітаміни"; catActive[2] = true;
        catIds[3] = 4; catNames[3] = "Шлунково-кишкові"; catActive[3] = false;
        catCount = 4;
        nextCatId = 5;

        medIds[0] = 1; medNames[0] = "Ібупрофен"; medCategoryIds[0] = 1; medQuantities[0] = 2; medCosts[0] = 180; medDates[0] = new DateTime(2026, 1, 15);
        medIds[1] = 2; medNames[1] = "Амоксицилін"; medCategoryIds[1] = 2; medQuantities[1] = 1; medCosts[1] = 240; medDates[1] = new DateTime(2026, 2, 10);
        medIds[2] = 3; medNames[2] = "Вітамін D3"; medCategoryIds[2] = 3; medQuantities[2] = 3; medCosts[2] = 450; medDates[2] = new DateTime(2026, 2, 20);
        medIds[3] = 4; medNames[3] = "Омепразол"; medCategoryIds[3] = 4; medQuantities[3] = 2; medCosts[3] = 210; medDates[3] = new DateTime(2026, 3, 5);
        medCount = 4;
        nextMedId = 5;
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        SeedInitialData();
        ShowCategories();
        Console.WriteLine("Перевірка перекладу коду 2 -> " + CategoryName(2));
        Console.WriteLine("Перевірка неіснуючого коду 99 -> " + CategoryName(99));
    }
}