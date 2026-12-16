using System;
using System.Text;

namespace Barbershop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            bool running = true;
            double[] values = new double[100];
            int count = 0;

            while (running)
            {
                ShowMenu();
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": ShowAbout(); Pause(); break;
                    case "2": ReadAndShowPriceTable(); Pause(); break;
                    case "3": ShowWorkloadTable(); Pause(); break;
                    case "4":
                        Console.Write("Введіть значення для додавання: ");
                        if (double.TryParse(Console.ReadLine(), out double newValue))
                            AddValue(values, ref count, newValue, values.Length);
                        else
                            Console.WriteLine("Помилка: введіть коректне число.");
                        ShowValues(values, count);
                        Pause();
                        break;
                    case "5":
                        if (count == 0)
                        {
                            Console.WriteLine("Масив порожній.");
                        }
                        else
                        {
                            Console.Write($"Введіть номер елемента для видалення (1–{count}): ");
                            if (int.TryParse(Console.ReadLine(), out int indexToRemove))
                                RemoveAt(values, ref count, indexToRemove - 1);
                            else
                                Console.WriteLine("Помилка: введіть цілий номер.");
                        }
                        ShowValues(values, count);
                        Pause();
                        break;
                    case "6":
                        Statistics(values, count, out double sum, out double average);
                        Console.WriteLine($"Сума: {sum:F2}");
                        Console.WriteLine($"Середнє значення: {average:F2}");
                        Pause();
                        break;
                    case "7":
                        FindMaximum(values, count, out double maximum, out int maximumIndex);
                        if (count == 0)
                            Console.WriteLine("Масив порожній — максимум не визначено.");
                        else
                            Console.WriteLine($"Найбільше значення: {maximum:F2}, номер: {maximumIndex + 1}");
                        Pause();
                        break;
                    case "8": DemonstratePassing(); Pause(); break;
                    case "0": running = false; ShowGoodbye(); break;
                    default: ShowInvalidChoice(); Pause(); break;
                }
            }
        }

        // Виводить головне меню.
        static void ShowMenu()
        {
            Console.WriteLine("=== БАРБЕРШОП ===");
            Console.WriteLine("1 — довідка про програму");
            Console.WriteLine("2 — таблиця вартості послуги");
            Console.WriteLine("3 — завантаженість майстрів за тиждень");
            Console.WriteLine("4 — додати значення до масиву");
            Console.WriteLine("5 — видалити значення за номером");
            Console.WriteLine("6 — показати статистику");
            Console.WriteLine("7 — знайти найбільше значення та його номер");
            Console.WriteLine("8 — демонстрація передавання за значенням і масивом");
            Console.WriteLine("0 — вихід");
            Console.Write("Ваш вибір: ");
        }

        // Виводить повідомлення про завершення програми.
        static void ShowGoodbye()
        {
            Console.WriteLine("До побачення!");
        }

        // Повідомляє про неправильний пункт меню.
        static void ShowInvalidChoice()
        {
            Console.WriteLine("Помилка: такого пункту меню немає.");
        }

        // Робить паузу та очищує екран після завершення дії.
        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу для повернення в меню...");
            Console.ReadKey(true);
            Console.Clear();
        }

        // Виводить тему проєкту, сутності та типи полів запису.
        static void ShowAbout()
        {
            Console.WriteLine("Тема проєкту: Барбершоп.");
            Console.WriteLine("Сутності: Користувач, Запис, Послуга (довідник).");
            Console.WriteLine("Поля сутності «Запис»:");
            Console.WriteLine("int      — номер запису;");
            Console.WriteLine("string   — клієнт;");
            Console.WriteLine("string   — майстер;");
            Console.WriteLine("int      — код послуги з довідника;");
            Console.WriteLine("DateTime — дата й час;");
            Console.WriteLine("int      — тривалість у хвилинах;");
            Console.WriteLine("double   — ціна;");
            Console.WriteLine("bool     — чи виконано.");
            Console.WriteLine("Підсумкові показники: завантаженість майстрів і виручка за тиждень.");
        }

        // Читає дійсне число, повторюючи запит, доки значення не буде в межах.
        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (!double.TryParse(input, out double value))
                {
                    Console.WriteLine("Помилка: потрібно ввести число.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: значення має бути в межах від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }

        // Читає ціле число, повторюючи запит, доки значення не буде в межах.
        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (!int.TryParse(input, out int value))
                {
                    Console.WriteLine("Помилка: потрібно ввести ціле число.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: значення має бути в межах від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }

        // Обчислює та повертає вартість послуги за тривалістю і погодинною ставкою.
        static double CalculateCost(double hours, double rate)
        {
            return hours * rate;
        }

        // Запитує межі та крок табуляції, після чого передає їх методу таблиці.
        static void ReadAndShowPriceTable()
        {
            double start = ReadDouble("Початок (години, 0,5–11,9): ", 0.5, 11.9);
            double end = ReadDouble("Кінець (години): ", start + 0.1, 12.0);
            double step = ReadDouble("Крок табуляції (години): ", 0.1, 12.0);

            ShowPriceTable(start, end, step);
        }

        // Табулює вартість послуги. Параметри: початок, кінець і крок.
        static void ShowPriceTable(double start, double end, double step)
        {
            const double pricePerHour = 350.0;

            Console.WriteLine("\nОрієнтовна вартість послуги (350 грн за годину)");
            Console.WriteLine($"{"Тривалість, год.",-20}{"Вартість, грн",16}");

            for (double hours = start; hours <= end + 1e-9; hours += step)
            {
                double price = CalculateCost(hours, pricePerHour);
                Console.WriteLine($"{hours,-20:F2}{price,16:F2}");
            }
        }

        // Повертає коротку назву дня за його порядковим номером.
        static string GetDayName(int index)
        {
            string[] days = { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Нд" };

            if (index < days.Length)
                return days[index];

            return "День " + (index + 1);
        }

        // Запитує розміри таблиці, створює масив і запускає введення та виведення даних.
        static void ShowWorkloadTable()
        {
            int rows = ReadInt("Введіть кількість майстрів (1–50): ", 1, 50);
            int columns = ReadInt("Введіть кількість днів (1–7): ", 1, 7);

            double[,] hours = new double[rows, columns];

            ReadWorkloadData(hours, rows, columns);
            PrintWorkloadTable(hours, rows, columns);
        }

        // Заповнює масив кількістю робочих годин кожного майстра за кожен день.
        static void ReadWorkloadData(double[,] hours, int rows, int columns)
        {
            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < columns; col++)
                {
                    string prompt = $"Години роботи майстра {row + 1}, {GetDayName(col)} (0–24): ";
                    hours[row, col] = ReadDouble(prompt, 0, 24);
                }
            }
        }

        // Повертає суму годин одного майстра за всі вибрані дні.
        static double CalculateRowTotal(double[,] hours, int row, int columns)
        {
            double total = 0;

            for (int col = 0; col < columns; col++)
                total += hours[row, col];

            return total;
        }

        // Повертає суму годин усіх майстрів за один день.
        static double CalculateColumnTotal(double[,] hours, int column, int rows)
        {
            double total = 0;

            for (int row = 0; row < rows; row++)
                total += hours[row, column];

            return total;
        }

        // Виводить заповнену таблицю та підсумки по рядках, стовпцях і загалом.
        static void PrintWorkloadTable(double[,] hours, int rows, int columns)
        {
            Console.WriteLine();
            Console.Write($"{"Майстер",-14}");

            for (int col = 0; col < columns; col++)
                Console.Write($"{GetDayName(col),10}");

            Console.WriteLine($"{"Разом",12}");

            for (int row = 0; row < rows; row++)
            {
                Console.Write($"{("Майстер " + (row + 1)),-14}");

                for (int col = 0; col < columns; col++)
                    Console.Write($"{hours[row, col],10:F1}");

                double rowTotal = CalculateRowTotal(hours, row, columns);
                Console.WriteLine($"{rowTotal,12:F1}");
            }

            Console.Write($"{"Разом",-14}");
            double grandTotal = 0;

            for (int col = 0; col < columns; col++)
            {
                double columnTotal = CalculateColumnTotal(hours, col, rows);
                Console.Write($"{columnTotal,10:F1}");
                grandTotal += columnTotal;
            }

            Console.WriteLine($"{grandTotal,12:F1}");
        }

        // Додає значення в наступну вільну комірку та змінює лічильник через ref.
        static void AddValue(double[] values, ref int count, double newValue, int capacity)
        {
            if (count == capacity)
            {
                Console.WriteLine("Місця більше немає.");
                return;
            }

            values[count] = newValue;
            count++;
            Console.WriteLine("Значення успішно додано.");
        }

        // Виводить лише заповнену частину масиву з порядковими номерами.
        static void ShowValues(double[] values, int count)
        {
            Console.WriteLine("\nНомер       Значення");
            for (int i = 0; i < count; i++)
                Console.WriteLine($"{i + 1,-12}{values[i]:F2}");
            Console.WriteLine($"Кількість елементів: {count}");
        }


        // Видаляє елемент за індексом, зсуваючи наступні елементи вліво.
        static void RemoveAt(double[] values, ref int count, int index)
        {
            if (index < 0 || index >= count)
            {
                Console.WriteLine("Помилка: такого номера елемента немає.");
                return;
            }

            for (int i = index; i < count - 1; i++)
                values[i] = values[i + 1];

            count--;
            values[count] = 0;
            Console.WriteLine("Елемент видалено.");
        }

        // Повертає суму та середнє значення через два out-параметри.
        static void Statistics(double[] values, int count, out double sum, out double average)
        {
            sum = 0;
            for (int i = 0; i < count; i++)
                sum += values[i];

            average = count > 0 ? sum / count : 0;
        }


        // Знаходить найбільший елемент і його індекс; порожній масив обробляється окремо.
        static void FindMaximum(double[] values, int count, out double maximum, out int index)
        {
            maximum = 0;
            index = -1;

            if (count == 0)
                return;

            maximum = values[0];
            index = 0;

            for (int i = 1; i < count; i++)
            {
                if (values[i] > maximum)
                {
                    maximum = values[i];
                    index = i;
                }
            }
        }

        // Демонструє: int без ref не змінює оригінал, елемент масиву змінюється.
        static void DemonstratePassing()
        {
            int number = 10;
            double[] sample = { 5, 10, 15 };

            Console.WriteLine($"До IncreaseValue: number = {number}");
            IncreaseValue(number);
            Console.WriteLine($"Після IncreaseValue: number = {number}");

            Console.WriteLine($"До ChangeFirst: sample[0] = {sample[0]}");
            ChangeFirst(sample);
            Console.WriteLine($"Після ChangeFirst: sample[0] = {sample[0]}");
        }

        // Змінює лише копію значення int.
        static void IncreaseValue(int value)
        {
            value += 100;
        }

        // Масив передається як посилання на той самий об'єкт, тому змінюється його елемент.
        static void ChangeFirst(double[] values)
        {
            if (values.Length > 0)
                values[0] += 100;
        }

    }
}
