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

            // Головний цикл: меню повторюється, доки користувач не вибере вихід.
            while (running)
            {
                Console.WriteLine("=== БАРБЕРШОП ===");
                Console.WriteLine("1 — довідка про програму");
                Console.WriteLine("2 — таблиця вартості послуги");
                Console.WriteLine("3 — завантаженість майстрів за тиждень");
                Console.WriteLine("0 — вихід");
                Console.Write("Ваш вибір: ");

                string? choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAbout();
                        Pause();
                        break;
                    case "2":
                        ShowPriceTable();
                        Pause();
                        break;
                    case "3":
                        ShowWorkloadTable();
                        Pause();
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("До побачення!");
                        break;
                    default:
                        Console.WriteLine("Помилка: такого пункту меню немає.");
                        Pause();
                        break;
                }
            }
        }

        // Довідка про тему, сутності та поля майбутнього запису.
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

        // Таблиця показує орієнтовну вартість залежно від тривалості послуги.
        static void ShowPriceTable()
        {
            const double pricePerHour = 350.0;

            Console.WriteLine("Орієнтовна вартість послуги (350 грн за годину)");
            Console.WriteLine($"{"Тривалість, год.",-20}{"Вартість, грн",16}");

            // Крок 0,5 години; 1e-9 захищає останній рядок від похибки double.
            for (double hours = 0.5; hours <= 4.0 + 1e-9; hours += 0.5)
            {
                double price = hours * pricePerHour;
                Console.WriteLine($"{hours,-20:F2}{price,16:F2}");
            }
        }

        // Назва дня для стовпця; після семи днів використовуємо номер дня.
        static string GetDayName(int index)
        {
            string[] days = { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Нд" };

            if (index < days.Length)
                return days[index];

            return "День " + (index + 1);
        }

        // Таблиця годин роботи майстрів за днями з підсумками по рядках і стовпцях.
        static void ShowWorkloadTable()
        {
            Console.Write("Введіть кількість майстрів (рядків): ");
            if (!int.TryParse(Console.ReadLine(), out int rows) || rows <= 0)
            {
                Console.WriteLine("Помилка: кількість майстрів має бути додатним цілим числом.");
                return;
            }

            Console.Write("Введіть кількість днів (стовпців): ");
            if (!int.TryParse(Console.ReadLine(), out int columns) || columns <= 0)
            {
                Console.WriteLine("Помилка: кількість днів має бути додатним цілим числом.");
                return;
            }

            double[,] hours = new double[rows, columns];
            double[] rowTotals = new double[rows];
            double[] columnTotals = new double[columns];

            // Користувач вводить кількість робочих годин для кожного майстра й дня.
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

            // Зовнішній цикл формує рядки, внутрішній — комірки кожного рядка.
            for (int row = 0; row < rows; row++)
            {
                Console.Write($"{("Майстер " + (row + 1)),-14}");

                for (int col = 0; col < columns; col++)
                    Console.Write($"{hours[row, col],10:F1}");

                Console.WriteLine($"{rowTotals[row],12:F1}");
            }

            // Нижній рядок містить підсумок кожного дня та загальну кількість годин.
            Console.Write($"{"Разом",-14}");

            for (int col = 0; col < columns; col++)
                Console.Write($"{columnTotals[col],10:F1}");

            double grandTotal = 0;
            for (int col = 0; col < columns; col++)
                grandTotal += columnTotals[col];

            Console.WriteLine($"{grandTotal,12:F1}");
        }

        // Пауза, щоб користувач встиг прочитати результат перед поверненням у меню.
        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу для повернення в меню...");
            Console.ReadKey(true);
            Console.Clear();
        }
    }
}
