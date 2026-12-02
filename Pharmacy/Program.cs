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

    static DateTime ReadDate(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (DateTime.TryParse(Console.ReadLine(), out DateTime dt))
                return dt;
            Console.WriteLine("Невірний формат дати (приклад: 2026-03-15 або 15.03.2026).");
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

    static int SelectActiveCategoryId()
    {
        int[] activeIndices = new int[CatCapacity];
        int activeCount = 0;

        for (int i = 0; i < catCount; i++)
        {
            if (catActive[i])
            {
                activeIndices[activeCount] = i;
                activeCount++;
            }
        }

        if (activeCount == 0)
        {
            Console.WriteLine("Немає активних категорій у довіднику.");
            return -1;
        }

        Console.WriteLine("Активні категорії:");
        for (int i = 0; i < activeCount; i++)
        {
            int idx = activeIndices[i];
            Console.WriteLine($"{i + 1}. {catNames[idx]}");
        }

        int choice = ReadInt("Оберіть номер категорії: ", 1, activeCount);
        int selectedIdx = activeIndices[choice - 1];
        return catIds[selectedIdx];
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
        Console.WriteLine($"Категорію «{catNames[idx]}» вимкнено.");
    }

    static void AddRecord()
    {
        if (medCount >= Capacity)
        {
            Console.WriteLine("Сховище записів заповнене.");
            return;
        }

        int chosenCatId = SelectActiveCategoryId();
        if (chosenCatId < 0)
            return;

        string name = ReadText("Назва препарату: ");
        int qty = ReadInt("Кількість упаковок: ", 1, 10000);
        int cost = ReadInt("Сума чека/вартості (грн): ", 1, 1000000);
        DateTime dt = ReadDate("Дата відпуску/приходу (рррр-мм-дд): ");

        medIds[medCount] = nextMedId;
        medNames[medCount] = name;
        medCategoryIds[medCount] = chosenCatId;
        medQuantities[medCount] = qty;
        medCosts[medCount] = cost;
        medDates[medCount] = dt;
        medCount++;
        nextMedId++;
        Console.WriteLine("Запис додано.");
    }

    static void ShowRecords()
    {
        Console.WriteLine("\n=== Записи аптеки ===");
        if (medCount == 0)
        {
            Console.WriteLine("Записів немає.");
            return;
        }

        for (int i = 0; i < medCount; i++)
        {
            string catLabel = CategoryName(medCategoryIds[i]);
            Console.WriteLine(
                $"{i + 1}. [ID {medIds[i]}] {medNames[i]} | Категорія: {catLabel} | " +
                $"К-сть: {medQuantities[i]} | Сума: {medCosts[i]} грн | Дата: {medDates[i]:yyyy-MM-dd}");
        }
    }

    static void SearchRecord()
    {
        if (medCount == 0)
        {
            Console.WriteLine("Записів немає.");
            return;
        }

        string query = ReadText("Введіть назву або частину назви препарату: ").ToLower();
        bool found = false;
        for (int i = 0; i < medCount; i++)
        {
            if (medNames[i].ToLower().Contains(query))
            {
                Console.WriteLine(
                    $"[ID {medIds[i]}] {medNames[i]} | Категорія: {CategoryName(medCategoryIds[i])} | " +
                    $"К-сть: {medQuantities[i]} | Сума: {medCosts[i]} грн | Дата: {medDates[i]:yyyy-MM-dd}");
                found = true;
            }
        }
        if (!found)
            Console.WriteLine("Нічого не знайдено.");
    }

    static void EditRecord()
    {
        if (medCount == 0)
        {
            Console.WriteLine("Записів немає.");
            return;
        }

        ShowRecords();
        int num = ReadInt("Оберіть номер запису для зміни (0 — скасувати): ", 0, medCount);
        if (num == 0)
            return;

        int idx = num - 1;
        medNames[idx] = ReadText("Нова назва препарату: ");
        int newCat = SelectActiveCategoryId();
        if (newCat >= 0)
            medCategoryIds[idx] = newCat;
        medQuantities[idx] = ReadInt("Нова кількість: ", 1, 10000);
        medCosts[idx] = ReadInt("Нова сума (грн): ", 1, 1000000);
        medDates[idx] = ReadDate("Нова дата (рррр-мм-дд): ");
        Console.WriteLine("Запис оновлено.");
    }

    static void DeleteRecord()
    {
        if (medCount == 0)
        {
            Console.WriteLine("Записів немає.");
            return;
        }

        ShowRecords();
        int num = ReadInt("Оберіть номер запису для видалення (0 — скасувати): ", 0, medCount);
        if (num == 0)
            return;

        int idx = num - 1;
        for (int i = idx; i < medCount - 1; i++)
        {
            medIds[i] = medIds[i + 1];
            medNames[i] = medNames[i + 1];
            medCategoryIds[i] = medCategoryIds[i + 1];
            medQuantities[i] = medQuantities[i + 1];
            medCosts[i] = medCosts[i + 1];
            medDates[i] = medDates[i + 1];
        }
        medCount--;
        Console.WriteLine("Запис видалено.");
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
        ShowRecords();
    }
}