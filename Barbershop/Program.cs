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

            while (running)
            {
                ShowMenu();
                string? choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": ShowAbout(); Pause(); break;
                    case "2": ShowPriceTable(0.5, 4.0, 0.5); Pause(); break;
                    case "3": ShowWorkloadTable(); Pause(); break;
                    case "0": running = false; Console.WriteLine("До побачення!"); break;
                    default: ShowInvalidChoice(); Pause(); break;
                }
            }
        }

        // Відображає головне меню програми.
        static void ShowMenu()
        {
            Console.WriteLine("=== БАРБЕРШОП ===");
            Console.WriteLine("1 — довідка про програму");
            Console.WriteLine("2 — таблиця вартості послуги");
            Console.WriteLine("3 — завантаженість майстрів за тиждень");
            Console.WriteLine("0 — вихід");
            Console.Write("Ваш вибір: ");
        }

        // Повідомляє про неправильний пункт меню.
        static void ShowInvalidChoice()
        {
            Console.WriteLine("Помилка: такого пункту меню немає.");
        }

        // Зупиняє виведення до натискання клавіші та очищує екран.
        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу для повернення в меню...");
            Console.ReadKey(true);
            Console.Clear();
        }

        // Виводить тему, сутності та поля запису.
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

        // Обчислює вартість послуги за тривалістю та погодинною ставкою.
        static double CalculateCost(double hours, double rate)
        {
            return hours * rate;
        }

        // Табулює вартість послуги на заданому проміжку з указаним кроком.
        static void ShowPriceTable(double start, double end, double step)
        {
            const double pricePerHour = 350.0;
            Console.WriteLine("Орієнтовна вартість послуги (350 грн за годину)");
            Console.WriteLine($"{"Тривалість, год.",-20}{"Вартість, грн",16}");

            for (double hours = start; hours <= end + 1e-9; hours += step)
            {
                double price = CalculateCost(hours, pricePerHour);
                Console.WriteLine($"{hours,-20:F2}{price,16:F2}");
            }
        }

        // Повертає назву дня тижня за його індексом.
        static string GetDayName(int index)
        {
            string[] days = { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Нд" };
            if (index < days.Length)
                return days[index];
            return "День " + (index + 1);
        }

        // Виводить таблицю робочих годин майстрів із підсумками.
        static void ShowWorkloadTable()
        {
            Console.Write("Введіть кількість майстрів (рядків): ");
            if (!int.TryParse(Console.ReadLine(), out int rows) || rows <= 0)
            {
                Console.WriteLine("Помилка: введіть додатне ціле число.");
                return;
            }

            Console.Write("Введіть кількість днів (стовпців): ");
            if (!int.TryParse(Console.ReadLine(), out int columns) || columns <= 0)
            {
                Console.WriteLine("Помилка: введіть додатне ціле число.");
                return;
            }

            double[,] hours = new double[rows, columns];
            double[] rowTotals = new double[rows];
            double[] columnTotals = new double[columns];

            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < columns; col++)
                {
                    Console.Write($"Години роботи майстра {row + 1}, {GetDayName(col)}: ");
                    if (!double.TryParse(Console.ReadLine(), out hours[row, col]) || hours[row, col] < 0)
                    {
                        Console.WriteLine("Помилка: введіть невід'ємне число.");
                        return;
                    }
                    rowTotals[row] += hours[row, col];
                    columnTotals[col] += hours[row, col];
                }
            }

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
                Console.WriteLine($"{rowTotals[row],12:F1}");
            }

            Console.Write($"{"Разом",-14}");
            for (int col = 0; col < columns; col++)
                Console.Write($"{columnTotals[col],10:F1}");

            double grandTotal = 0;
            for (int col = 0; col < columns; col++)
                grandTotal += columnTotals[col];
            Console.WriteLine($"{grandTotal,12:F1}");
        }
    }
}
