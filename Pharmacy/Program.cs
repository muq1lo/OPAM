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

    static int CategoryIndexById(int id)
    {
        for (int i = 0; i < catCount; i++)
        {
            if (catIds[i] == id)
                return i;
        }
        return -1;
    }

    // Будує двовимірний масив [категорія, місяць 0..11]:
    // byCost == false -> кількість записів; byCost == true -> сума medCosts
    static int[,] BuildGrid(bool byCost)
    {
        int[,] grid = new int[catCount, 12];
        for (int k = 0; k < medCount; k++)
        {
            int row = CategoryIndexById(medCategoryIds[k]);
            int col = medDates[k].Month - 1;
            if (row >= 0 && col >= 0 && col < 12)
            {
                if (byCost)
                    grid[row, col] += medCosts[k];
                else
                    grid[row, col] += 1;
            }
        }
        return grid;
    }

    static void PrintPivotTable(int[,] grid, string title)
    {
        Console.WriteLine($"\n=== {title} ===");
        if (catCount == 0)
        {
            Console.WriteLine("Довідник категорій порожній — немає рядків для таблиці.");
            return;
        }

        int rows = grid.GetLength(0);
        int cols = grid.GetLength(1);

        Console.Write($"{"Категорія",-18}");
        for (int j = 0; j < cols; j++)
        {
            Console.Write($"{j + 1,5}");
        }
        Console.WriteLine($"{"Разом",7}");

        int[] colTotals = new int[cols];
        int rowSumsTotal = 0;

        for (int i = 0; i < rows; i++)
        {
            int rowTotal = 0;
            string label = catNames[i].Length > 17 ? catNames[i].Substring(0, 17) : catNames[i];
            Console.Write($"{label,-18}");

            for (int j = 0; j < cols; j++)
            {
                int val = grid[i, j];
                Console.Write($"{val,5}");
                rowTotal += val;
                colTotals[j] += val;
            }

            Console.WriteLine($"{rowTotal,7}");
            rowSumsTotal += rowTotal;
        }

        int colSumsTotal = 0;
        Console.Write($"{"Разом",-18}");
        for (int j = 0; j < cols; j++)
        {
            Console.Write($"{colTotals[j],5}");
            colSumsTotal += colTotals[j];
        }
        Console.WriteLine($"{rowSumsTotal,7}");

        Console.WriteLine($"Перевірка: сума рядків = {rowSumsTotal}, сума стовпців = {colSumsTotal} -> " +
                          (rowSumsTotal == colSumsTotal ? "ЗБІГАЄТЬСЯ" : "ПОМИЛКА"));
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
        PrintPivotTable(BuildGrid(false), "Зведена таблиця: кількість записів (категорія x місяць)");
        PrintPivotTable(BuildGrid(true), "Зведена таблиця: сума вартості, грн (категорія x місяць)");
    }
}