using System;
using System.Globalization;
using System.Text;

namespace Barbershop
{
    internal class Program
    {
        const int Capacity = 100;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            // Паралельні масиви: однаковий індекс у кожному масиві — один запис.
            int[] ids = new int[Capacity];
            string[] clients = new string[Capacity];
            string[] masters = new string[Capacity];
            int[] serviceCodes = new int[Capacity];
            DateTime[] dates = new DateTime[Capacity];
            int[] durations = new int[Capacity];
            double[] prices = new double[Capacity];
            bool[] completed = new bool[Capacity];

            int count = 0;
            int nextId = 1;
            bool running = true;

            while (running)
            {
                ShowMenu();
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ShowAllRecords(ids, clients, masters, serviceCodes, dates,
                            durations, prices, completed, count);
                        Pause();
                        break;
                    case "2":
                        AddRecord(ids, clients, masters, serviceCodes, dates,
                            durations, prices, completed, ref count, ref nextId);
                        Pause();
                        break;
                    case "3":
                        FillSampleRecords(ids, clients, masters, serviceCodes, dates,
                            durations, prices, completed, ref count, ref nextId);
                        Pause();
                        break;
                    case "4":
                        ShowSummary(ids, masters, dates, durations, prices, count);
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

        // Виводить головне меню програми.
        static void ShowMenu()
        {
            Console.WriteLine("=== БАРБЕРШОП ===");
            Console.WriteLine("1 — показати всі записи");
            Console.WriteLine("2 — додати запис");
            Console.WriteLine("3 — заповнити прикладами (5–7 записів)");
            Console.WriteLine("4 — підсумкові показники");
            Console.WriteLine("0 — вихід");
            Console.Write("Ваш вибір: ");
        }

        // Виводить усі записи, перебираючи тільки заповнену частину масивів.
        static void ShowAllRecords(int[] ids, string[] clients, string[] masters,
            int[] serviceCodes, DateTime[] dates, int[] durations, double[] prices,
            bool[] completed, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"{"№",4} {"Клієнт",-18} {"Майстер",-16} {"Посл.",6} {"Дата й час",-19} {"Хв.",5} {"Ціна",9} {"Виконано",10}");

            for (int i = 0; i < count; i++)
            {
                string mark = completed[i] ? "так" : "ні";
                Console.WriteLine($"{ids[i],4} {clients[i],-18} {masters[i],-16} {serviceCodes[i],6} {dates[i],-19:dd.MM.yyyy HH:mm} {durations[i],5} {prices[i],9:F2} {mark,10}");
            }

            Console.WriteLine($"\nУсього записів: {count}.");
        }

        // Додає шість готових записів для швидкої перевірки таблиці.
        static void FillSampleRecords(int[] ids, string[] clients, string[] masters,
            int[] serviceCodes, DateTime[] dates, int[] durations, double[] prices,
            bool[] completed, ref int count, ref int nextId)
        {
            string[] sampleClients = { "Іван Петренко", "Олег Коваль", "Андрій Мельник", "Максим Бойко", "Дмитро Шевчук", "Павло Ткач" };
            string[] sampleMasters = { "Артем", "Богдан", "Артем", "Ілля", "Богдан", "Ілля" };
            int[] sampleServices = { 1, 2, 1, 3, 2, 1 };
            int[] sampleDurations = { 30, 45, 30, 60, 45, 30 };
            double[] samplePrices = { 400, 600, 400, 800, 600, 400 };
            bool[] sampleCompleted = { true, true, false, true, false, false };

            int added = 0;
            for (int i = 0; i < sampleClients.Length && count < Capacity; i++)
            {
                ids[count] = nextId++;
                clients[count] = sampleClients[i];
                masters[count] = sampleMasters[i];
                serviceCodes[count] = sampleServices[i];
                dates[count] = DateTime.Now.Date.AddDays(-i).AddHours(10 + i);
                durations[count] = sampleDurations[i];
                prices[count] = samplePrices[i];
                completed[count] = sampleCompleted[i];
                count++;
                added++;
            }

            Console.WriteLine($"Додано тестових записів: {added}.");
            if (added == 0)
                Console.WriteLine("Сховище заповнене.");
        }

        // Підсумкові показники будуть обчислюватися окремими методами.
        static void ShowSummary(int[] ids, string[] masters, DateTime[] dates,
            int[] durations, double[] prices, int count)
        {
            Console.WriteLine("Підсумкові показники буде розраховано після додавання записів.");
        }

        // Робить паузу перед поверненням до меню.
        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу для продовження...");
            Console.ReadKey(true);
            Console.Clear();
        }
    }
}