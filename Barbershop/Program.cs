using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace Barbershop
{
    internal class Program
    {
        const int Capacity = 100;
        const string CsvSeparator = ";";

        // Масиви третьої сутності — користувачі.
        const int UserCapacity = 50;
        static int[] userIds = new int[UserCapacity];
        static string[] logins = new string[UserCapacity];
        static int[] passwordHashes = new int[UserCapacity];
        static string[] fullNames = new string[UserCapacity];
        static string[] roles = new string[UserCapacity];
        static bool[] userActive = new bool[UserCapacity];
        static int userCount = 0;
        static int nextUserId = 1;
        static int currentUserIndex = -1;
        static string currentRole = "";
        static bool hasUnsavedChanges = false;

        // Довідник послуг: код, назва та ознака активності.
        const int CatCapacity = 20;
        static int[] catIds = new int[CatCapacity];
        static string[] catNames = new string[CatCapacity];
        static bool[] catActive = new bool[CatCapacity];
        static int catCount = 0;
        static int nextCatId = 1;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            // Паралельні масиви записів барбершопу.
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

            // Автоматичне завантаження при запуску: довідник -> записи -> користувачі.
            Console.WriteLine("Робоча папка даних: " + AppContext.BaseDirectory);
            LoadAll(ids, clients, masters, serviceCodes, dates, durations, prices,
                completed, ref count, ref nextId);

            if (catCount == 0) EnsureDefaultCategories();
            if (userCount == 0) EnsureFirstAdministrator();

            // До успішного входу користувач не може відкрити основне меню.
            while (currentUserIndex < 0)
            {
                Console.WriteLine("\n=== АВТОРИЗАЦІЯ БАРБЕРШОПУ ===");
                Console.WriteLine("1 — увійти");
                Console.WriteLine("2 — зареєструватися");
                Console.WriteLine("0 — вихід");
                Console.Write("Ваш вибір: ");
                string authChoice = Console.ReadLine() ?? "";
                if (authChoice == "1")
                    currentUserIndex = Login();
                else if (authChoice == "2")
                {
                    if (Register()) currentUserIndex = userCount - 1;
                }
                else if (authChoice == "0")
                {
                    SaveBeforeExit(ids, clients, masters, serviceCodes, dates, durations,
                        prices, completed, count, nextId);
                    Console.WriteLine("До побачення!");
                    return;
                }
                else Console.WriteLine("Оберіть 1, 2 або 0.");
            }

            currentRole = roles[currentUserIndex];
            Console.WriteLine($"Вітаємо, {fullNames[currentUserIndex]}! Роль: {currentRole}.");

            bool running = true;
            while (running)
            {
                bool isAdmin = currentRole == "адміністратор";
                ShowMenu(isAdmin);
                string choice = Console.ReadLine() ?? "";

                if (isAdmin)
                {
                    switch (choice)
                    {
                        case "1": ShowAllRecords(ids, clients, masters, serviceCodes, dates, durations, prices, completed, count); Pause(); break;
                        case "2": AddRecord(ids, clients, masters, serviceCodes, dates, durations, prices, completed, ref count, ref nextId); Pause(); break;
                        case "3": SearchRecords(ids, clients, masters, serviceCodes, dates, durations, prices, completed, count); Pause(); break;
                        case "4": EditRecord(ids, clients, masters, serviceCodes, dates, durations, prices, completed, count); Pause(); break;
                        case "5": DeleteRecord(ids, clients, masters, serviceCodes, dates, durations, prices, completed, ref count); Pause(); break;
                        case "6": ShowPivotTable(serviceCodes, dates, prices, count); Pause(); break;
                        case "7": SaveAll(ids, clients, masters, serviceCodes, dates, durations, prices, completed, count, nextId); Pause(); break;
                        case "8": LoadAll(ids, clients, masters, serviceCodes, dates, durations, prices, completed, ref count, ref nextId); if (currentUserIndex >= 0) currentRole = roles[currentUserIndex]; else { Console.WriteLine("Обліковий запис не знайдено. Завершуємо сеанс."); running = false; } Pause(); break;
                        case "9": CsvMenu(ids, clients, masters, serviceCodes, dates, durations, prices, completed, ref count, ref nextId); Pause(); break;
                        case "10": ShowSummary(ids, masters, dates, durations, prices, count); Pause(); break;
                        case "11": ManageCategories(); Pause(); break;
                        case "12": FillSampleRecords(ids, clients, masters, serviceCodes, dates, durations, prices, completed, ref count, ref nextId); Pause(); break;
                        case "13": ChangePassword(); Pause(); break;
                        case "14": ShowCharacterCodes(); Pause(); break;
                        case "0":
                            SaveBeforeExit(ids, clients, masters, serviceCodes, dates, durations,
                                prices, completed, count, nextId);
                            running = false;
                            break;
                        default: Console.WriteLine("Помилка: такого пункту меню немає."); Pause(); break;
                    }
                }
                else
                {
                    switch (choice)
                    {
                        case "1": ShowAllRecords(ids, clients, masters, serviceCodes, dates, durations, prices, completed, count); Pause(); break;
                        case "2": SearchRecords(ids, clients, masters, serviceCodes, dates, durations, prices, completed, count); Pause(); break;
                        case "3": ShowPivotTable(serviceCodes, dates, prices, count); Pause(); break;
                        case "4": ShowSummary(ids, masters, dates, durations, prices, count); Pause(); break;
                        case "5": ChangePassword(); Pause(); break;
                        case "6": ShowCharacterCodes(); Pause(); break;
                        case "7": SaveAll(ids, clients, masters, serviceCodes, dates, durations, prices, completed, count, nextId); Pause(); break;
                        case "8": CsvMenu(ids, clients, masters, serviceCodes, dates, durations, prices, completed, ref count, ref nextId); Pause(); break;
                        case "0":
                            SaveBeforeExit(ids, clients, masters, serviceCodes, dates, durations,
                                prices, completed, count, nextId);
                            running = false;
                            break;
                        default: Console.WriteLine("Помилка: такого пункту меню немає."); Pause(); break;
                    }
                }
            }
            Console.WriteLine("До побачення!");
        }

        // Створює початкового адміністратора, якщо сховище користувачів порожнє.
        static void EnsureFirstAdministrator()
        {
            if (userCount != 0) return;
            userIds[0] = nextUserId++;
            logins[0] = "admin";
            passwordHashes[0] = PasswordHash("Admin1234");
            fullNames[0] = "Головний адміністратор";
            roles[0] = "адміністратор";
            userActive[0] = true;
            userCount = 1;
            hasUnsavedChanges = true;
            Console.WriteLine("Створено початкового адміністратора: логін admin, пароль Admin1234.");
            Console.WriteLine("Після входу рекомендується змінити початковий пароль.");
        }

        // Реєструє користувача; роль завжди призначається програмою.
        static bool Register()
        {
            if (userCount >= UserCapacity)
            {
                Console.WriteLine("Більше користувачів додати не можна.");
                return false;
            }

            string login;
            while (true)
            {
                login = ReadText("Логін (3–20 символів): ");
                if (login.Length < 3 || login.Length > 20)
                {
                    Console.WriteLine("Логін має містити від 3 до 20 символів.");
                    continue;
                }
                bool exists = false;
                for (int i = 0; i < userCount; i++)
                    if (logins[i].Equals(login, StringComparison.OrdinalIgnoreCase))
                    { exists = true; break; }
                if (!exists) break;
                Console.WriteLine("Такий логін уже зайнятий.");
            }

            string password = ReadPassword("Пароль (не менше 4 символів): ");
            while (password.Length < 4)
            {
                Console.WriteLine("Пароль закороткий.");
                password = ReadPassword("Введіть пароль ще раз (не менше 4 символів): ");
            }

            string name = ReadName("Прізвище та ім'я: ", 40);
            userIds[userCount] = nextUserId++;
            logins[userCount] = login;
            passwordHashes[userCount] = PasswordHash(password);
            fullNames[userCount] = name;
            roles[userCount] = "користувач";
            userActive[userCount] = true;
            userCount++;
            hasUnsavedChanges = true;
            Console.WriteLine($"Користувача {login} створено. Призначено роль «користувач».");
            return true;
        }

        // Перевіряє логін, відбиток пароля та активність облікового запису.
        static int Login()
        {
            string login = ReadText("Логін: ");
            string password = ReadPassword("Пароль: ");
            int hash = PasswordHash(password);
            for (int i = 0; i < userCount; i++)
            {
                if (logins[i].Equals(login, StringComparison.OrdinalIgnoreCase)
                    && passwordHashes[i] == hash && userActive[i])
                    return i;
            }
            Console.WriteLine("Неправильний логін або пароль.");
            return -1;
        }

        // Змінює пароль лише після перевірки поточного та двох однакових нових паролів.
        static void ChangePassword()
        {
            if (currentUserIndex < 0 || currentUserIndex >= userCount)
            {
                Console.WriteLine("Спочатку потрібно увійти.");
                return;
            }
            string current = ReadPassword("Поточний пароль: ");
            if (PasswordHash(current) != passwordHashes[currentUserIndex])
            {
                Console.WriteLine("Поточний пароль неправильний.");
                return;
            }
            string first = ReadPassword("Новий пароль: ");
            if (first.Length < 4)
            {
                Console.WriteLine("Новий пароль має містити щонайменше 4 символи.");
                return;
            }
            string second = ReadPassword("Повторіть новий пароль: ");
            if (first != second)
            {
                Console.WriteLine("Нові паролі не збігаються.");
                return;
            }
            passwordHashes[currentUserIndex] = PasswordHash(first);
            hasUnsavedChanges = true;
            Console.WriteLine("Пароль успішно змінено.");
        }

        // Перевіряє роль безпосередньо в методі, який виконує адміністративну дію.
        static bool EnsureAdminAccess(string action)
        {
            if (currentRole == "адміністратор") return true;
            Console.WriteLine($"Доступ заборонено: дія «{action}» доступна лише адміністратору.");
            return false;
        }


        // Навчальний відбиток пароля; це не криптографічний захист.
        static int PasswordHash(string password)
        {
            int hash = 7;
            unchecked
            {
                for (int i = 0; i < password.Length; i++)
                    hash = hash * 31 + (int)password[i];
            }
            return hash;
        }

        // Читає пароль без показу символів, відображаючи замість них зірочки.
        static string ReadPassword(string prompt)
        {
            Console.Write(prompt);
            string password = "";
            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    return password;
                }
                if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0)
                    {
                        password = password.Substring(0, password.Length - 1);
                        Console.Write("\b \b");
                    }
                    continue;
                }
                if (!char.IsControl(key.KeyChar))
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
            }
        }

        // Виводить символ, його код Unicode та кількість байтів у UTF-8.
        static void ShowCharacterCodes()
        {
            Console.Write("Введіть рядок для дослідження: ");
            string value = Console.ReadLine() ?? "";
            int symbolCount = 0;
            Console.WriteLine("ASCII охоплює коди 0–127; Unicode задає код символу, а UTF-8 — його байтове подання.");
            Console.WriteLine();
            Console.WriteLine($"{"Символ",-12} {"Код Unicode",16} {"Байтів UTF-8",14}");
            foreach (Rune rune in value.EnumerateRunes())
            {
                string symbol = rune.ToString();
                int bytes = Encoding.UTF8.GetByteCount(symbol);
                Console.WriteLine($"{symbol,-12} U+{rune.Value:X4} ({rune.Value,5}) {bytes,10}");
                symbolCount++;
            }
            Console.WriteLine($"Символів Unicode: {symbolCount}; байтів UTF-8: {Encoding.UTF8.GetByteCount(value)}.");
            Console.WriteLine($"Довжина string.Length (UTF-16): {value.Length}.");
        }


        // Формує шлях до файлу в робочій папці застосунку.
        static string PathTo(string name)
        {
            return Path.Combine(AppContext.BaseDirectory, name);
        }

        // Кодує текстове поле, щоб роздільник ; не пошкодив формат рядка.
        static string EncodeField(string value)
        {
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(value ?? ""));
        }

        static string DecodeField(string value)
        {
            return Encoding.UTF8.GetString(Convert.FromBase64String(value));
        }

        // Формат файлів: заголовок META;кількість;наступнийКод, далі поля через ;.
        // Текстові поля кодуються Base64 у UTF-8, дата — O, дробові — InvariantCulture.
        // Зберігає всі три сутності одним пунктом меню.
        static void SaveAll(int[] ids, string[] clients, string[] masters,
            int[] serviceCodes, DateTime[] dates, int[] durations, double[] prices,
            bool[] completed, int count, int nextId)
        {
            string recordsPath = PathTo("records.txt");
            string categoriesPath = PathTo("categories.txt");
            string usersPath = PathTo("users.txt");

            try
            {
                string[] categoryLines = new string[catCount + 1];
                categoryLines[0] = "META;" + catCount + ";" + nextCatId;
                for (int i = 0; i < catCount; i++)
                    categoryLines[i + 1] = string.Join(";", catIds[i],
                        EncodeField(catNames[i]), catActive[i]);

                string[] recordLines = new string[count + 1];
                recordLines[0] = "META;" + count + ";" + nextId;
                for (int i = 0; i < count; i++)
                    recordLines[i + 1] = string.Join(";",
                        ids[i], EncodeField(clients[i]), EncodeField(masters[i]),
                        serviceCodes[i], dates[i].ToString("O", CultureInfo.InvariantCulture),
                        durations[i], prices[i].ToString("R", CultureInfo.InvariantCulture),
                        completed[i]);

                string[] userLines = new string[userCount + 1];
                userLines[0] = "META;" + userCount + ";" + nextUserId;
                for (int i = 0; i < userCount; i++)
                    userLines[i + 1] = string.Join(";",
                        userIds[i], EncodeField(logins[i]), passwordHashes[i],
                        EncodeField(fullNames[i]), EncodeField(roles[i]), userActive[i]);

                File.WriteAllLines(categoriesPath, categoryLines, Encoding.UTF8);
                File.WriteAllLines(recordsPath, recordLines, Encoding.UTF8);
                File.WriteAllLines(usersPath, userLines, Encoding.UTF8);

                hasUnsavedChanges = false;
                Console.WriteLine("Усі три файли успішно збережено.");
                Console.WriteLine("Записів: " + count + "; послуг: " + catCount +
                    "; користувачів: " + userCount + ".");
            }
            catch (IOException ex)
            {
                Console.WriteLine("Помилка запису файлів: " + ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine("Немає дозволу на запис файлів: " + ex.Message);
            }
        }

        // Завантажує довідник перед записами, а потім облікові записи.
        static void LoadAll(int[] ids, string[] clients, string[] masters,
            int[] serviceCodes, DateTime[] dates, int[] durations, double[] prices,
            bool[] completed, ref int count, ref int nextId)
        {
            if (currentUserIndex >= 0 && !EnsureAdminAccess("завантаження даних")) return;
            if (hasUnsavedChanges)
            {
                Console.Write("Є незбережені зміни. Завантажити файл і відкинути їх? (так/ні): ");
                string answer = Console.ReadLine()?.Trim().ToLowerInvariant() ?? "";
                if (answer != "так" && answer != "т" && answer != "yes" && answer != "y")
                {
                    Console.WriteLine("Завантаження скасовано.");
                    return;
                }
            }

            string previousLogin = currentUserIndex >= 0 ? logins[currentUserIndex] : "";
            string categoriesPath = PathTo("categories.txt");
            string recordsPath = PathTo("records.txt");
            string usersPath = PathTo("users.txt");
            Console.WriteLine("Файли даних:");
            Console.WriteLine(categoriesPath);
            Console.WriteLine(recordsPath);
            Console.WriteLine(usersPath);

            try
            {
                // 1. Довідник послуг.
                catCount = 0;
                nextCatId = 1;
                if (File.Exists(categoriesPath))
                {
                    string[] lines = File.ReadAllLines(categoriesPath, Encoding.UTF8);
                    if (lines.Length > 0)
                    {
                        string[] meta = lines[0].Split(';');
                        if (meta.Length == 3 && meta[0] == "META")
                            int.TryParse(meta[2], out nextCatId);
                        if (nextCatId < 1) nextCatId = 1;
                        for (int i = 1; i < lines.Length && catCount < CatCapacity; i++)
                        {
                            if (string.IsNullOrWhiteSpace(lines[i])) continue;
                            string[] parts = lines[i].Split(';');
                            if (parts.Length != 3 ||
                                !int.TryParse(parts[0], out int id) ||
                                !bool.TryParse(parts[2], out bool active)) continue;
                            try
                            {
                                string name = DecodeField(parts[1]);
                                if (name.Length == 0 || CategoryNameExists(name)) continue;
                                catIds[catCount] = id;
                                catNames[catCount] = name;
                                catActive[catCount] = active;
                                catCount++;
                                if (id >= nextCatId) nextCatId = id + 1;
                            }
                            catch (FormatException ex) { Console.WriteLine($"Пропущено некоректне текстове поле у файлі (рядок {i + 1}): {ex.Message}"); }
                        }
                    }
                    Console.WriteLine("Завантажено послуг: " + catCount + ".");
                }
                else Console.WriteLine("Файл довідника не знайдено — буде створено початковий довідник.");

                // 2. Записи завантажуються після довідника, щоб коди послуг були відомі.
                count = 0;
                nextId = 1;
                if (File.Exists(recordsPath))
                {
                    string[] lines = File.ReadAllLines(recordsPath, Encoding.UTF8);
                    if (lines.Length > 0)
                    {
                        string[] meta = lines[0].Split(';');
                        if (meta.Length == 3 && meta[0] == "META")
                            int.TryParse(meta[2], out nextId);
                        if (nextId < 1) nextId = 1;
                        for (int i = 1; i < lines.Length && count < Capacity; i++)
                        {
                            if (string.IsNullOrWhiteSpace(lines[i])) continue;
                            string[] parts = lines[i].Split(';');
                            if (parts.Length != 8 ||
                                !int.TryParse(parts[0], out int id) || id <= 0 || id == int.MaxValue ||
                                !int.TryParse(parts[3], out int serviceCode) ||
                                !DateTime.TryParseExact(parts[4], "O", CultureInfo.InvariantCulture,
                                    DateTimeStyles.RoundtripKind, out DateTime date) ||
                                !int.TryParse(parts[5], out int duration) ||
                                !double.TryParse(parts[6], NumberStyles.Float,
                                    CultureInfo.InvariantCulture, out double price) ||
                                !bool.TryParse(parts[7], out bool isCompleted) ||
                                duration < 1 || duration > 480 ||
                                double.IsNaN(price) || double.IsInfinity(price) ||
                                price < 0 || price > 100000) continue;
                            try
                            {
                                string client = DecodeField(parts[1]);
                                string master = DecodeField(parts[2]);
                                ids[count] = id;
                                clients[count] = client;
                                masters[count] = master;
                                serviceCodes[count] = serviceCode;
                                dates[count] = date;
                                durations[count] = duration;
                                prices[count] = price;
                                completed[count] = isCompleted;
                                count++;
                                if (id >= nextId) nextId = id + 1;
                            }
                            catch (FormatException ex) { Console.WriteLine($"Пропущено некоректне текстове поле у файлі (рядок {i + 1}): {ex.Message}"); }
                        }
                    }
                    Console.WriteLine("Завантажено записів: " + count + ".");
                }
                else Console.WriteLine("Файл записів не знайдено — сховище записів порожнє.");

                // 3. Користувачі та відбитки паролів.
                userCount = 0;
                nextUserId = 1;
                if (File.Exists(usersPath))
                {
                    string[] lines = File.ReadAllLines(usersPath, Encoding.UTF8);
                    if (lines.Length > 0)
                    {
                        string[] meta = lines[0].Split(';');
                        if (meta.Length == 3 && meta[0] == "META")
                            int.TryParse(meta[2], out nextUserId);
                        if (nextUserId < 1) nextUserId = 1;
                        for (int i = 1; i < lines.Length && userCount < UserCapacity; i++)
                        {
                            if (string.IsNullOrWhiteSpace(lines[i])) continue;
                            string[] parts = lines[i].Split(';');
                            if (parts.Length != 6 ||
                                !int.TryParse(parts[0], out int id) ||
                                !int.TryParse(parts[2], out int hash) ||
                                !bool.TryParse(parts[5], out bool active)) continue;
                            try
                            {
                                string login = DecodeField(parts[1]);
                                string fullName = DecodeField(parts[3]);
                                string role = DecodeField(parts[4]);
                                if (login.Length == 0 || (role != "користувач" && role != "адміністратор")) continue;
                                bool duplicate = false;
                                for (int j = 0; j < userCount; j++)
                                    if (logins[j].Equals(login, StringComparison.OrdinalIgnoreCase))
                                    { duplicate = true; break; }
                                if (duplicate) continue;
                                userIds[userCount] = id;
                                logins[userCount] = login;
                                passwordHashes[userCount] = hash;
                                fullNames[userCount] = fullName;
                                roles[userCount] = role;
                                userActive[userCount] = active;
                                userCount++;
                                if (id >= nextUserId) nextUserId = id + 1;
                            }
                            catch (FormatException ex) { Console.WriteLine($"Пропущено некоректне текстове поле у файлі (рядок {i + 1}): {ex.Message}"); }
                        }
                    }
                    Console.WriteLine("Завантажено користувачів: " + userCount + ".");
                }
                else Console.WriteLine("Файл користувачів не знайдено — буде створено адміністратора.");

                hasUnsavedChanges = false;
                if (catCount == 0)
                {
                    EnsureDefaultCategories();
                    hasUnsavedChanges = true;
                }
                if (userCount == 0)
                {
                    EnsureFirstAdministrator();
                    hasUnsavedChanges = true;
                }

                // Після завантаження визначаємо індекс поточного користувача за логіном.
                if (currentUserIndex >= 0)
                {
                    currentUserIndex = -1;
                    for (int i = 0; i < userCount; i++)
                        if (logins[i].Equals(previousLogin, StringComparison.OrdinalIgnoreCase) && userActive[i])
                        { currentUserIndex = i; break; }
                    if (currentUserIndex >= 0) currentRole = roles[currentUserIndex];
                }
                Console.WriteLine("Завантаження завершено.");
            }
            catch (IOException ex)
            {
                Console.WriteLine("Помилка читання файлів: " + ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine("Немає дозволу на читання файлів: " + ex.Message);
            }
        }

        // Перевіряє, чи назва вже є у довіднику.
        static bool CategoryNameExists(string name)
        {
            for (int i = 0; i < catCount; i++)
                if (catNames[i].Equals(name, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        // Запитує збереження перед виходом, якщо дані змінювалися.
        static void SaveBeforeExit(int[] ids, string[] clients, string[] masters,
            int[] serviceCodes, DateTime[] dates, int[] durations, double[] prices,
            bool[] completed, int count, int nextId)
        {
            if (!hasUnsavedChanges) return;
            Console.Write("Є незбережені зміни. Зберегти перед виходом? (так/ні): ");
            string answer = Console.ReadLine()?.Trim().ToLowerInvariant() ?? "";
            if (answer == "так" || answer == "т" || answer == "yes" || answer == "y")
                SaveAll(ids, clients, masters, serviceCodes, dates, durations, prices,
                    completed, count, nextId);
            else
                Console.WriteLine("Зміни залишилися незбереженими.");
        }

        // Будує меню відповідно до ролі авторизованого користувача.
        static void ShowMenu(bool isAdmin)
        {
            Console.WriteLine("\n=== БАРБЕРШОП ===");
            Console.WriteLine($"Користувач: {fullNames[currentUserIndex]} | Роль: {currentRole}");
            if (isAdmin)
            {
                Console.WriteLine("1 — перегляд записів");
                Console.WriteLine("2 — додати запис");
                Console.WriteLine("3 — пошук записів");
                Console.WriteLine("4 — змінити запис");
                Console.WriteLine("5 — видалити запис");
                Console.WriteLine("6 — зведена таблиця");
                Console.WriteLine("7 — зберегти всі дані у файли");
                Console.WriteLine("8 — завантажити всі дані з файлів");
                Console.WriteLine("9 — експорт та імпорт CSV");
                Console.WriteLine("10 — підсумкові показники");
                Console.WriteLine("11 — довідник послуг");
                Console.WriteLine("12 — заповнити прикладами");
                Console.WriteLine("13 — змінити пароль");
                Console.WriteLine("14 — дослід кодів символів і UTF-8");
            }
            else
            {
                Console.WriteLine("1 — перегляд записів");
                Console.WriteLine("2 — пошук записів");
                Console.WriteLine("3 — зведена таблиця");
                Console.WriteLine("4 — підсумкові показники");
                Console.WriteLine("5 — змінити пароль");
                Console.WriteLine("6 — дослід кодів символів і UTF-8");
                Console.WriteLine("7 — зберегти дані");
                Console.WriteLine("8 — експорт та імпорт CSV");
            }
            Console.WriteLine("0 — вихід");
            Console.Write("Ваш вибір: ");
        }


        // Екранує текстове поле CSV: спершу подвоює лапки, потім огортає поле.
        static string EscapeCsv(string? value)
        {
            if (value == null) return "";
            string quote = ((char)34).ToString();
            bool needQuotes = value.Contains(CsvSeparator) ||
                value.Contains(quote) || value.Contains("\n") || value.Contains("\r");
            if (!needQuotes) return value;
            return quote + value.Replace(quote, quote + quote) + quote;
        }

        // Розбирає один рядок CSV; лапки всередині поля мають бути подвоєні.
        static bool ParseCsvLine(string line, out string[] fields)
        {
            fields = new string[8];
            int fieldIndex = 0;
            int i = 0;
            while (i < line.Length)
            {
                if (fieldIndex >= fields.Length) return false;
                StringBuilder value = new StringBuilder();
                if (line[i] == (char)34)
                {
                    i++;
                    bool closed = false;
                    while (i < line.Length)
                    {
                        if (line[i] == (char)34)
                        {
                            if (i + 1 < line.Length && line[i + 1] == (char)34)
                            {
                                value.Append((char)34);
                                i += 2;
                            }
                            else
                            {
                                i++;
                                closed = true;
                                break;
                            }
                        }
                        else value.Append(line[i++]);
                    }
                    if (!closed) return false;
                    if (i < line.Length && !line.Substring(i).StartsWith(CsvSeparator, StringComparison.Ordinal))
                        return false;
                }
                else
                {
                    while (i < line.Length && !line.Substring(i).StartsWith(CsvSeparator, StringComparison.Ordinal))
                    {
                        if (line[i] == (char)34) return false;
                        value.Append(line[i++]);
                    }
                }

                fields[fieldIndex++] = value.ToString();
                if (i < line.Length)
                {
                    i += CsvSeparator.Length;
                    if (i == line.Length)
                    {
                        if (fieldIndex >= fields.Length) return false;
                        fields[fieldIndex++] = "";
                    }
                }
            }
            return fieldIndex == fields.Length;
        }

        // Експортує записи у CSV, сумісний з Excel та LibreOffice.
        static void ExportCsv(int[] ids, string[] clients, string[] masters,
            int[] serviceCodes, DateTime[] dates, int[] durations, double[] prices,
            bool[] completed, int count)
        {
            string path = PathTo("records.csv");
            string[] lines = new string[count + 1];
            lines[0] = string.Join(CsvSeparator, "Номер", "Клієнт", "Майстер",
                "Код послуги", "Дата й час", "Тривалість", "Вартість", "Виконано");
            for (int i = 0; i < count; i++)
            {
                lines[i + 1] = string.Join(CsvSeparator,
                    ids[i].ToString(CultureInfo.InvariantCulture),
                    EscapeCsv(clients[i]), EscapeCsv(masters[i]),
                    serviceCodes[i].ToString(CultureInfo.InvariantCulture),
                    dates[i].ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture),
                    durations[i].ToString(CultureInfo.InvariantCulture),
                    prices[i].ToString("F2", CultureInfo.InvariantCulture),
                    completed[i].ToString());
            }

            try
            {
                File.WriteAllLines(path, lines, new UTF8Encoding(true));
                Console.WriteLine("Експортовано записів: " + count);
                Console.WriteLine("CSV-файл: " + path);
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("Папку для експорту не знайдено.");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Немає прав для запису CSV-файлу.");
            }
            catch (IOException ex)
            {
                Console.WriteLine("Не вдалося записати CSV-файл: " + ex.Message);
                Console.WriteLine("Перевірте, чи не відкритий файл в Excel.");
            }
        }

        // Меню обміну CSV: експорт доступний усім, імпорт — адміністратору.
        static void CsvMenu(int[] ids, string[] clients, string[] masters,
            int[] serviceCodes, DateTime[] dates, int[] durations, double[] prices,
            bool[] completed, ref int count, ref int nextId)
        {
            Console.WriteLine("\n=== ОБМІН CSV ===");
            Console.WriteLine("1 — експортувати записи у CSV");
            Console.WriteLine("2 — імпортувати записи з CSV");
            Console.WriteLine("0 — назад");
            int choice = ReadInt("Ваш вибір: ", 0, 2);
            if (choice == 1)
                ExportCsv(ids, clients, masters, serviceCodes, dates, durations, prices, completed, count);
            else if (choice == 2)
                ImportCsv(ids, clients, masters, serviceCodes, dates, durations, prices, completed,
                    ref count, ref nextId);
        }

        // Імпортує зовнішній CSV, пропускаючи пошкоджені рядки та звітуючи про причини.
        static void ImportCsv(int[] ids, string[] clients, string[] masters,
            int[] serviceCodes, DateTime[] dates, int[] durations, double[] prices,
            bool[] completed, ref int count, ref int nextId)
        {
            if (!EnsureAdminAccess("імпорт CSV")) return;

            Console.WriteLine("1 — додати записи до наявних");
            Console.WriteLine("2 — замінити всі наявні записи");
            int mode = ReadInt("Оберіть режим імпорту: ", 1, 2);
            string path = PathTo("records.csv");

            try
            {
                string[] lines = File.ReadAllLines(path, Encoding.UTF8);
                int firstDataLine = 0;
                if (lines.Length > 0)
                {
                    string[] firstFields;
                    if (!ParseCsvLine(lines[0], out firstFields) ||
                        !int.TryParse(firstFields[0], NumberStyles.Integer,
                            CultureInfo.InvariantCulture, out int firstId))
                        firstDataLine = 1; // Перший рядок — заголовок.
                }

                // Замінюємо сховище лише після успішного відкриття файлу.
                if (mode == 2)
                {
                    count = 0;
                    nextId = 1;
                }

                int read = 0;
                int accepted = 0;
                int rejected = 0;
                int overflow = 0;
                string[] problems = new string[lines.Length];

                for (int lineIndex = firstDataLine; lineIndex < lines.Length; lineIndex++)
                {
                    string line = lines[lineIndex];
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    read++;
                    int displayLine = lineIndex + 1;

                    if (!ParseCsvLine(line, out string[] parts))
                    {
                        problems[rejected++] = $"рядок {displayLine}: неправильний формат CSV або кількість полів не дорівнює 8";
                        continue;
                    }

                    if (!int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int id) || id <= 0 || id == int.MaxValue)
                    {
                        problems[rejected++] = $"рядок {displayLine}: номер «{parts[0]}» має бути додатним цілим числом меншим за {int.MaxValue}";
                        continue;
                    }
                    if (!int.TryParse(parts[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out int serviceCode) || serviceCode <= 0)
                    {
                        problems[rejected++] = $"рядок {displayLine}: код послуги «{parts[3]}» некоректний";
                        continue;
                    }
                    if (!DateTime.TryParseExact(parts[4], "dd.MM.yyyy HH:mm",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                    {
                        problems[rejected++] = $"рядок {displayLine}: дата й час «{parts[4]}» некоректні";
                        continue;
                    }
                    if (!int.TryParse(parts[5], NumberStyles.Integer, CultureInfo.InvariantCulture, out int duration) ||
                        duration < 1 || duration > 480)
                    {
                        problems[rejected++] = $"рядок {displayLine}: тривалість «{parts[5]}» має бути від 1 до 480 хвилин";
                        continue;
                    }
                    if (!double.TryParse(parts[6], NumberStyles.Float, CultureInfo.InvariantCulture, out double price) ||
                        double.IsNaN(price) || double.IsInfinity(price) || price < 0 || price > 100000)
                    {
                        problems[rejected++] = $"рядок {displayLine}: вартість «{parts[6]}» некоректна";
                        continue;
                    }
                    if (!bool.TryParse(parts[7], out bool isCompleted))
                    {
                        problems[rejected++] = $"рядок {displayLine}: статус «{parts[7]}» має бути True або False";
                        continue;
                    }
                    if (string.IsNullOrWhiteSpace(parts[1]) || string.IsNullOrWhiteSpace(parts[2]))
                    {
                        problems[rejected++] = $"рядок {displayLine}: клієнт і майстер не можуть бути порожніми";
                        continue;
                    }

                    bool duplicate = false;
                    for (int j = 0; j < count; j++)
                        if (ids[j] == id) { duplicate = true; break; }
                    if (duplicate)
                    {
                        problems[rejected++] = $"рядок {displayLine}: номер запису {id} вже існує";
                        continue;
                    }

                    if (count >= Capacity)
                    {
                        overflow++;
                        problems[rejected++] = $"рядок {displayLine}: сховище заповнене, запис не вміщується";
                        continue;
                    }

                    ids[count] = id;
                    clients[count] = parts[1];
                    masters[count] = parts[2];
                    serviceCodes[count] = serviceCode;
                    dates[count] = date;
                    durations[count] = duration;
                    prices[count] = price;
                    completed[count] = isCompleted;
                    count++;
                    accepted++;
                    if (id >= nextId) nextId = id + 1;
                }

                hasUnsavedChanges = hasUnsavedChanges || accepted > 0 || mode == 2;
                Console.WriteLine("\n=== ЗВІТ ІМПОРТУ CSV ===");
                Console.WriteLine("Прочитано рядків: " + read);
                Console.WriteLine("Прийнято: " + accepted);
                Console.WriteLine("Відкинуто: " + rejected);
                for (int i = 0; i < problems.Length; i++)
                    if (problems[i] != null) Console.WriteLine(problems[i]);
                if (overflow > 0)
                    Console.WriteLine($"Поза межами сховища: {overflow} рядків — досягнуто ліміту {Capacity} записів.");
                Console.WriteLine("Усього записів у сховищі: " + count);
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("CSV-файл records.csv не знайдено.");
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("Папку з CSV-файлом не знайдено.");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Немає прав для читання CSV-файлу.");
            }
            catch (IOException ex)
            {
                Console.WriteLine("Не вдалося прочитати CSV-файл: " + ex.Message);
                Console.WriteLine("Перевірте, чи файл не використовується іншою програмою.");
            }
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
            Console.WriteLine($"{"№",4} {"Клієнт",-18} {"Майстер",-16} {"Послуга",-22} {"Дата й час",-19} {"Хв.",5} {"Ціна",9} {"Виконано",10}");

            for (int i = 0; i < count; i++)
            {
                string mark = completed[i] ? "так" : "ні";
                Console.WriteLine($"{ids[i],4} {Fit(clients[i],18)} {Fit(masters[i],16)} {Fit(CategoryName(serviceCodes[i]),22)} {dates[i],-19:dd.MM.yyyy HH:mm} {durations[i],5} {prices[i],9:F2} {mark,10}");
            }

            Console.WriteLine($"\nУсього записів: {count}.");
        }

        // Додає шість готових записів для швидкої перевірки таблиці.
        static void FillSampleRecords(int[] ids, string[] clients, string[] masters,
            int[] serviceCodes, DateTime[] dates, int[] durations, double[] prices,
            bool[] completed, ref int count, ref int nextId)
        {
            if (!EnsureAdminAccess("заповнення тестовими записами")) return;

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
            else hasUnsavedChanges = true;
        }

        // Пошук за клієнтом, майстром, ціною або всіма текстовими полями.
        static void SearchRecords(int[] ids, string[] clients, string[] masters, int[] serviceCodes, DateTime[] dates, int[] durations, double[] prices, bool[] completed, int count)
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            Console.WriteLine("1 — пошук за клієнтом");
            Console.WriteLine("2 — пошук за майстром");
            Console.WriteLine("3 — пошук за діапазоном ціни");
            Console.WriteLine("4 — пошук за всіма текстовими полями");
            int option = ReadInt("Ваш вибір: ", 1, 4);
            if (option == 3)
            {
                double from = ReadDouble("Мінімальна ціна: ", 0, 100000);
                double to = ReadDouble("Максимальна ціна: ", 0, 100000);
                while (from > to)
                {
                    Console.WriteLine("Нижня межа не може бути більшою за верхню.");
                    from = ReadDouble("Мінімальна ціна: ", 0, 100000);
                    to = ReadDouble("Максимальна ціна: ", 0, 100000);
                }
                int found = 0;
                for (int i = 0; i < count; i++)
                    if (prices[i] >= from && prices[i] <= to)
                    { PrintRecord(ids, clients, masters, serviceCodes, dates, durations, prices, completed, i); found++; }
                Console.WriteLine($"Знайдено записів: {found}.");
                return;
            }

            Console.WriteLine("1 — збіг будь-де в рядку (IndexOf)");
            Console.WriteLine("2 — збіг тільки з початку значення (StartsWith)");
            int mode = ReadInt("Режим пошуку: ", 1, 2);
            string prompt = option == 1 ? "Ім’я або частина імені клієнта: "
                : option == 2 ? "Ім’я або частина імені майстра: "
                : "Запит для пошуку в усіх текстових полях: ";
            Console.Write(prompt);
            string query = Normalize(Console.ReadLine());
            if (query.Length == 0)
            {
                Console.WriteLine("Порожній запит. Нічого шукати.");
                return;
            }

            int matches = 0;
            for (int i = 0; i < count; i++)
            {
                bool clientMatch = option == 1 || option == 4
                    ? TextMatches(clients[i], query, mode == 2) : false;
                bool masterMatch = option == 2 || option == 4
                    ? TextMatches(masters[i], query, mode == 2) : false;
                string serviceName = CategoryName(serviceCodes[i]);
                bool serviceMatch = option == 4
                    ? TextMatches(serviceName, query, mode == 2) : false;

                if (clientMatch || masterMatch || serviceMatch)
                {
                    PrintRecord(ids, clients, masters, serviceCodes, dates, durations, prices, completed, i);
                    if (clientMatch) Console.WriteLine("   Збіг у полі: клієнт.");
                    if (masterMatch) Console.WriteLine("   Збіг у полі: майстер.");
                    if (serviceMatch) Console.WriteLine("   Збіг у полі: назва послуги.");
                    matches++;
                }
            }
            Console.WriteLine(matches == 0
                ? $"За запитом «{query}» нічого не знайдено."
                : $"Знайдено записів: {matches}.");
        }

        // Порівнює нормалізований текст без урахування регістру.
        static bool TextMatches(string value, string query, bool fromStart)
        {
            string normalizedValue = Normalize(value);
            if (fromStart)
                return normalizedValue.StartsWith(query, StringComparison.OrdinalIgnoreCase);
            return normalizedValue.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        // Виводить один запис за його індексом у паралельних масивах.
        static void PrintRecord(int[] ids, string[] clients, string[] masters, int[] serviceCodes, DateTime[] dates, int[] durations, double[] prices, bool[] completed, int index)
        {
            string status = completed[index] ? "так" : "ні";
            Console.WriteLine($"{ids[index],4} | {Fit(clients[index],18)} | {Fit(masters[index],16)} | {Fit(CategoryName(serviceCodes[index]),22)} | {dates[index]:dd.MM.yyyy HH:mm} | {durations[index]} хв. | {prices[index]:F2} грн | виконано: {status}");
        }

        // Повертає індекс запису за унікальним номером або -1, якщо його немає.
        static int FindIndexById(int[] ids, int count, int id)
        {
            for (int i = 0; i < count; i++) if (ids[i] == id) return i;
            return -1;
        }

        // Змінює вибраний запис; порожній Enter залишає відповідне поле без змін.
        static void EditRecord(int[] ids, string[] clients, string[] masters, int[] serviceCodes, DateTime[] dates, int[] durations, double[] prices, bool[] completed, int count)
        {
            if (!EnsureAdminAccess("редагування запису")) return;

            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            int id = ReadInt("Номер запису для зміни: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);
            if (index == -1) { Console.WriteLine($"Запис №{id} не знайдено."); return; }
            Console.WriteLine("Поточний запис:");
            Console.WriteLine($"{ids[index]} | {clients[index]} | {masters[index]} | послуга {serviceCodes[index]} | {dates[index]:dd.MM.yyyy HH:mm} | {durations[index]} хв. | {prices[index]:F2} грн | виконано: {(completed[index] ? "так" : "ні")}");

            string? text;
            while (true)
            {
                Console.Write($"Клієнт [{clients[index]}] (Enter — без змін): ");
                text = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(text)) break;
                string normalized = Normalize(text);
                if (LooksLikeName(normalized) && normalized.Length <= 100)
                { clients[index] = normalized; break; }
                Console.WriteLine("Некоректне ім’я: потрібні щонайменше дві літери, без цифр; максимум 100 символів.");
            }

            while (true)
            {
                Console.Write($"Майстер [{masters[index]}] (Enter — без змін): ");
                text = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(text)) break;
                string normalized = Normalize(text);
                if (LooksLikeName(normalized) && normalized.Length <= 100)
                { masters[index] = normalized; break; }
                Console.WriteLine("Некоректне ім’я: потрібні щонайменше дві літери, без цифр; максимум 100 символів.");
            }

            Console.Write($"Послуга [{CategoryName(serviceCodes[index])}] (1 — змінити, Enter — без змін): ");
            text = Console.ReadLine();
            if (text == "1")
            {
                int selectedCode = SelectActiveCategory();
                if (selectedCode >= 0) serviceCodes[index] = selectedCode;
            }

            Console.Write($"Дата й час [{dates[index]:dd.MM.yyyy HH:mm}] (Enter — без змін): ");
            text = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(text))
            {
                while (!DateTime.TryParseExact(text, "dd.MM.yyyy HH:mm", CultureInfo.GetCultureInfo("uk-UA"), DateTimeStyles.None, out DateTime newDate))
                { Console.Write("Невірний формат. Введіть дд.мм.рррр ГГ:хх: "); text = Console.ReadLine(); }
                dates[index] = DateTime.ParseExact(text!, "dd.MM.yyyy HH:mm", CultureInfo.GetCultureInfo("uk-UA"));
            }

            Console.Write($"Тривалість [{durations[index]}] хв. (Enter — без змін): ");
            text = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(text))
            {
                while (!int.TryParse(text, out int duration) || duration < 1 || duration > 480)
                { Console.Write("Введіть число 1–480: "); text = Console.ReadLine(); }
                durations[index] = int.Parse(text!);
            }

            Console.Write($"Ціна [{prices[index]:F2}] грн (Enter — без змін): ");
            text = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(text))
            {
                while ((!double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out double price) && !double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out price)) || price < 0 || price > 100000)
                { Console.Write("Введіть ціну 0–100000: "); text = Console.ReadLine(); }
                if (double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out double parsedPrice)) prices[index] = parsedPrice;
                else prices[index] = double.Parse(text!, CultureInfo.InvariantCulture);
            }

            Console.Write($"Виконано [{(completed[index] ? "так" : "ні")}] (так/ні, Enter — без змін): ");
            text = Console.ReadLine()?.Trim().ToLower();
            if (text == "так" || text == "т" || text == "yes" || text == "y") completed[index] = true;
            else if (text == "ні" || text == "н" || text == "no" || text == "n") completed[index] = false;
            else if (!string.IsNullOrEmpty(text)) Console.WriteLine("Невідома відповідь — поле залишено без змін.");

            hasUnsavedChanges = true;
            Console.WriteLine("Запис оновлено.");
        }

        // Видаляє запис після підтвердження та зсуває всі паралельні масиви вліво.
        static void DeleteRecord(int[] ids, string[] clients, string[] masters, int[] serviceCodes, DateTime[] dates, int[] durations, double[] prices, bool[] completed, ref int count)
        {
            if (!EnsureAdminAccess("видалення запису")) return;

            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            int id = ReadInt("Номер запису для видалення: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);
            if (index == -1) { Console.WriteLine($"Запис №{id} не знайдено."); return; }
            Console.Write($"Справді видалити запис №{id} ({clients[index]})? (так/ні): ");
            string? answer = Console.ReadLine()?.Trim().ToLower();
            if (answer != "так" && answer != "т" && answer != "yes" && answer != "y")
            { Console.WriteLine("Видалення скасовано."); return; }

            for (int i = index; i < count - 1; i++)
            {
                ids[i] = ids[i + 1];
                clients[i] = clients[i + 1];
                masters[i] = masters[i + 1];
                serviceCodes[i] = serviceCodes[i + 1];
                dates[i] = dates[i + 1];
                durations[i] = durations[i + 1];
                prices[i] = prices[i + 1];
                completed[i] = completed[i + 1];
            }
            count--;
            hasUnsavedChanges = true;
            Console.WriteLine($"Запис №{id} видалено. Залишилося записів: {count}.");
        }

        // Збирає всі поля, перевіряє їх і записує повний запис у паралельні масиви.
        static void AddRecord(int[] ids, string[] clients, string[] masters,
            int[] serviceCodes, DateTime[] dates, int[] durations, double[] prices,
            bool[] completed, ref int count, ref int nextId)
        {
            if (!EnsureAdminAccess("додавання запису")) return;

            if (count >= Capacity)
            {
                Console.WriteLine("Сховище заповнене. Неможливо додати новий запис.");
                return;
            }
            if (nextId <= 0 || nextId == int.MaxValue)
            {
                Console.WriteLine("Неможливо створити запис: лічильник номерів досяг граничного значення.");
                return;
            }

            string client = ReadName("Клієнт (ім’я та прізвище): ", 100);
            string master = ReadName("Майстер: ", 100);
            int serviceCode = SelectActiveCategory();
            if (serviceCode < 0) return;
            DateTime date = ReadDate("Дата й час (дд.мм.рррр ГГ:хх): ");
            int duration = ReadInt("Тривалість у хвилинах (1–480): ", 1, 480);
            double price = ReadDouble("Ціна (0–100000 грн): ", 0, 100000);
            bool isCompleted = ReadBool("Запис виконано? (так/ні): ");

            // Записуємо всі поля тільки після успішного введення.
            ids[count] = nextId;
            clients[count] = client;
            masters[count] = master;
            serviceCodes[count] = serviceCode;
            dates[count] = date;
            durations[count] = duration;
            prices[count] = price;
            completed[count] = isCompleted;

            count++;
            nextId++;
            hasUnsavedChanges = true;
            Console.WriteLine($"Запис успішно додано. Його номер: {ids[count - 1]}.");
        }

        // Нормалізує текст: прибирає крайні пробіли й стискає повторні пробіли.
        static string Normalize(string? input)
        {
            if (input == null) return "";
            string result = input.Trim();
            while (result.Contains("  "))
                result = result.Replace("  ", " ");
            return result;
        }

        // Вирівнює короткий текст і обрізає довгий, залишаючи три крапки.
        static string Fit(string value, int width)
        {
            if (width <= 0) return "";
            if (value.Length <= width) return value.PadRight(width);
            if (width <= 3) return value.Substring(0, width);
            return value.Substring(0, width - 3) + "...";
        }

        // Перевіряє, що рядок містить щонайменше дві літери й лише дозволені символи.
        static bool LooksLikeName(string value)
        {
            int letters = 0;
            if (value.Length < 2) return false;
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (char.IsLetter(c)) letters++;
                else if (c != ' ' && c != '-' && c != (char)39)
                    return false;
            }
            return letters >= 2;
        }

        // Читає ім'я або назву з нормалізацією, обмеженням довжини та перевіркою символів.
        static string ReadName(string prompt, int maxLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = Normalize(Console.ReadLine());
                if (!LooksLikeName(value))
                {
                    Console.WriteLine("Введіть щонайменше дві літери. Дозволені літери, пробіли, дефіс і апостроф.");
                    continue;
                }
                if (value.Length > maxLength)
                {
                    Console.WriteLine($"Довжина не повинна перевищувати {maxLength} символів.");
                    continue;
                }
                return value;
            }
        }

        // Читає непорожній текстовий запит після нормалізації.
        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = Normalize(Console.ReadLine());
                if (value.Length > 0) return value;
                Console.WriteLine("Помилка: текст не може бути порожнім.");
            }
        }

        // Читає ціле число в заданому діапазоні.
        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int value) &&
                    value >= min && value <= max)
                    return value;

                Console.WriteLine($"Введіть ціле число від {min} до {max}.");
            }
        }

        // Читає дійсне число в заданому діапазоні.
        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (double.TryParse(input, NumberStyles.Float,
                    CultureInfo.CurrentCulture, out double value) &&
                    value >= min && value <= max)
                    return value;

                // Додатково приймаємо крапку як десятковий роздільник.
                if (double.TryParse(input, NumberStyles.Float,
                    CultureInfo.InvariantCulture, out value) &&
                    value >= min && value <= max)
                    return value;

                Console.WriteLine($"Введіть число від {min} до {max}.");
            }
        }

        // Читає дату й час у форматі дд.мм.рррр ГГ:хх.
        static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (DateTime.TryParseExact(input, "dd.MM.yyyy HH:mm",
                    CultureInfo.GetCultureInfo("uk-UA"),
                    DateTimeStyles.None, out DateTime value))
                    return value;

                Console.WriteLine("Формат дати: 25.12.2026 14:30.");
            }
        }

        // Перетворює відповідь так/ні на значення bool.
        static bool ReadBool(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? answer = Console.ReadLine()?.Trim().ToLower();

                if (answer == "так" || answer == "т" || answer == "yes" || answer == "y")
                    return true;
                if (answer == "ні" || answer == "н" || answer == "no" || answer == "n")
                    return false;

                Console.WriteLine("Введіть «так» або «ні».");
            }
        }

        // Виводить усі підсумкові показники, отримані одним проходом масиву.
        static void ShowSummary(int[] ids, string[] masters, DateTime[] dates, int[] durations, double[] prices, int count)
        {
            CalculateSummary(ids, dates, prices, count, out int totalRecords, out double weeklyRevenue,
                out double minPrice, out int minId, out double maxPrice, out int maxId, out double averagePrice);

            if (totalRecords == 0)
            { Console.WriteLine("Сховище порожнє — підсумки обчислити неможливо."); return; }

            Console.WriteLine($"Кількість записів: {totalRecords}");
            Console.WriteLine($"Виручка за поточний тиждень: {weeklyRevenue:F2} грн.");
            Console.WriteLine($"Найменша ціна: {minPrice:F2} грн (запис №{minId}).");
            Console.WriteLine($"Найбільша ціна: {maxPrice:F2} грн (запис №{maxId}).");
            Console.WriteLine($"Середня ціна: {averagePrice:F2} грн.");

            Console.WriteLine("\\nЗавантаженість майстрів:");
            for (int i = 0; i < count; i++)
            {
                bool alreadyShown = false;
                for (int j = 0; j < i; j++)
                    if (masters[j].Equals(masters[i], StringComparison.OrdinalIgnoreCase)) { alreadyShown = true; break; }
                if (!alreadyShown)
                    Console.WriteLine($"{masters[i]}: {CalculateMasterWorkload(masters, durations, count, masters[i]):F1} год.");
            }
        }

        // За один цикл рахує кількість, тижневу виручку, мінімум, максимум і середню ціну.
        static void CalculateSummary(int[] ids, DateTime[] dates, double[] prices, int count,
            out int totalRecords, out double weeklyRevenue, out double minPrice, out int minId,
            out double maxPrice, out int maxId, out double averagePrice)
        {
            totalRecords = count;
            weeklyRevenue = 0;
            minPrice = 0; minId = -1;
            maxPrice = 0; maxId = -1;
            averagePrice = 0;
            if (count == 0) return;

            DateTime today = DateTime.Today;
            int daysFromMonday = ((int)today.DayOfWeek + 6) % 7;
            DateTime weekStart = today.AddDays(-daysFromMonday);
            DateTime weekEnd = weekStart.AddDays(7);
            double sum = 0;
            minPrice = prices[0]; maxPrice = prices[0];
            minId = ids[0]; maxId = ids[0];

            for (int i = 0; i < count; i++)
            {
                sum += prices[i];
                if (dates[i] >= weekStart && dates[i] < weekEnd) weeklyRevenue += prices[i];
                if (prices[i] < minPrice) { minPrice = prices[i]; minId = ids[i]; }
                if (prices[i] > maxPrice) { maxPrice = prices[i]; maxId = ids[i]; }
            }
            averagePrice = sum / count;
        }

        // Повертає суму цін записів поточного календарного тижня (з понеділка).
        static double CalculateWeeklyRevenue(DateTime[] dates, double[] prices, int count)
        {
            DateTime today = DateTime.Today;
            int daysFromMonday = ((int)today.DayOfWeek + 6) % 7;
            DateTime weekStart = today.AddDays(-daysFromMonday);
            DateTime weekEnd = weekStart.AddDays(7);
            double total = 0;

            for (int i = 0; i < count; i++)
            {
                if (dates[i] >= weekStart && dates[i] < weekEnd)
                    total += prices[i];
            }

            return total;
        }

        // Повертає загальну тривалість записів конкретного майстра в годинах.
        static double CalculateMasterWorkload(string[] masters, int[] durations,
            int count, string masterName)
        {
            int totalMinutes = 0;

            for (int i = 0; i < count; i++)
            {
                if (masters[i].Equals(masterName, StringComparison.OrdinalIgnoreCase))
                    totalMinutes += durations[i];
            }

            return totalMinutes / 60.0;
        }


        // Додає початкові послуги, якщо довідник ще порожній.
        static void EnsureDefaultCategories()
        {
            if (catCount > 0) return;
            AddCategoryDirect("Стрижка");
            AddCategoryDirect("Стрижка бороди");
            AddCategoryDirect("Комплекс");
            AddCategoryDirect("Гоління");
        }

        // Додає послугу з унікальною назвою.
        static void AddCategoryDirect(string name)
        {
            if (catCount >= CatCapacity) return;
            for (int i = 0; i < catCount; i++)
                if (catNames[i].Equals(name, StringComparison.OrdinalIgnoreCase)) return;
            catIds[catCount] = nextCatId++;
            catNames[catCount] = name;
            catActive[catCount] = true;
            catCount++;
            hasUnsavedChanges = true;
        }

        // Перетворює код послуги на назву; невідомий код не спричиняє помилки.
        static string CategoryName(int id)
        {
            for (int i = 0; i < catCount; i++)
                if (catIds[i] == id) return catNames[i];
            return "(невідома)";
        }

        // Повертає індекс послуги за кодом або -1.
        static int CategoryIndex(int id)
        {
            for (int i = 0; i < catCount; i++)
                if (catIds[i] == id) return i;
            return -1;
        }

        // Показує довідник і дозволяє додати або вимкнути послугу.
        static void ManageCategories()
        {
            if (!EnsureAdminAccess("керування довідником послуг")) return;

            bool back = false;
            while (!back)
            {
                Console.WriteLine("\n=== ДОВІДНИК ПОСЛУГ ===");
                ShowCategories();
                Console.WriteLine("1 — додати послугу");
                Console.WriteLine("2 — вимкнути послугу");
                Console.WriteLine("0 — назад");
                int choice = ReadInt("Ваш вибір: ", 0, 2);
                if (choice == 1) AddCategory();
                else if (choice == 2) DeactivateCategory();
                else back = true;
            }
        }

        // Виводить усі послуги, включно з вимкненими.
        static void ShowCategories()
        {
            if (catCount == 0) { Console.WriteLine("Довідник порожній."); return; }
            Console.WriteLine("Код | Назва послуги | Статус");
            for (int i = 0; i < catCount; i++)
                Console.WriteLine($"{catIds[i],3} | {Fit(catNames[i],24)} | {(catActive[i] ? "активна" : "вимкнена")}");
        }

        static void AddCategory()
        {
            if (!EnsureAdminAccess("додавання послуги")) return;

            if (catCount >= CatCapacity) { Console.WriteLine("Довідник заповнений."); return; }
            string name = ReadName("Назва нової послуги: ", 100);
            for (int i = 0; i < catCount; i++)
                if (catNames[i].Equals(name, StringComparison.OrdinalIgnoreCase))
                { Console.WriteLine("Така назва вже є в довіднику."); return; }
            AddCategoryDirect(name);
            hasUnsavedChanges = true;
            Console.WriteLine("Послугу додано.");
        }

        // Не видаляє послугу фізично, щоб старі записи зберегли її назву.
        static void DeactivateCategory()
        {
            if (!EnsureAdminAccess("вимкнення послуги")) return;

            int id = ReadInt("Код послуги для вимкнення: ", 1, int.MaxValue);
            int index = CategoryIndex(id);
            if (index < 0) { Console.WriteLine("Послугу не знайдено."); return; }
            if (!catActive[index]) { Console.WriteLine("Послуга вже вимкнена."); return; }
            catActive[index] = false;
            hasUnsavedChanges = true;
            Console.WriteLine($"Послугу «{catNames[index]}» вимкнено. Старі записи збережено.");
        }

        // Показує активні послуги та повертає код обраної послуги.
        static int SelectActiveCategory()
        {
            int activeCount = 0;
            Console.WriteLine("Доступні послуги:");
            for (int i = 0; i < catCount; i++)
                if (catActive[i])
                { Console.WriteLine($"{catIds[i]} — {catNames[i]}"); activeCount++; }
            if (activeCount == 0)
            {
                Console.WriteLine("Немає активних послуг. Спочатку додайте або активуйте послугу.");
                return -1;
            }
            while (true)
            {
                int id = ReadInt("Введіть код послуги: ", 1, int.MaxValue);
                int index = CategoryIndex(id);
                if (index >= 0 && catActive[index]) return id;
                Console.WriteLine("Оберіть код наявної активної послуги.");
            }
        }


        // Будує матрицю: рядки — послуги, стовпці — місяці.
        // Один параметр перемикає підрахунок кількості записів або суми вартості.
        static double[,] BuildGrid(int[] serviceCodes, DateTime[] dates,
            double[] prices, int count, bool sumPrices)
        {
            double[,] grid = new double[catCount, 12];
            for (int k = 0; k < count; k++)
            {
                int row = CategoryIndex(serviceCodes[k]);
                int col = dates[k].Month - 1;
                if (row >= 0 && col >= 0 && col < 12)
                {
                    if (sumPrices) grid[row, col] += prices[k];
                    else grid[row, col]++;
                }
            }
            return grid;
        }

        // Виводить зведену таблицю з підсумками по рядках, стовпцях і загалом.
        static void ShowPivotTable(int[] serviceCodes, DateTime[] dates,
            double[] prices, int count)
        {
            Console.WriteLine("1 — кількість записів");
            Console.WriteLine("2 — сума вартості записів (грн)");
            int mode = ReadInt("Оберіть режим: ", 1, 2);
            bool sumPrices = mode == 2;
            double[,] grid = BuildGrid(serviceCodes, dates, prices, count, sumPrices);
            int rows = grid.GetLength(0);
            int cols = grid.GetLength(1);
            string[] months = { "Січ", "Лют", "Бер", "Кві", "Тра", "Чер",
                "Лип", "Сер", "Вер", "Жов", "Лис", "Гру" };

            Console.WriteLine();
            Console.Write($"{"Послуга",-24}");
            for (int j = 0; j < cols; j++) Console.Write($"{months[j],9}");
            Console.WriteLine($"{"Разом",11}");

            double[] colTotals = new double[cols];
            double grandTotal = 0;
            double rowTotalsSum = 0;

            for (int i = 0; i < rows; i++)
            {
                double rowTotal = 0;
                Console.Write($"{catNames[i],-24}");
                for (int j = 0; j < cols; j++)
                {
                    rowTotal += grid[i, j];
                    colTotals[j] += grid[i, j];
                    Console.Write($"{(sumPrices ? grid[i, j].ToString("F2") : grid[i, j].ToString("F0")),9}");
                }
                Console.WriteLine($"{rowTotal,11:F2}");
                grandTotal += rowTotal;
                rowTotalsSum += rowTotal;
            }

            Console.Write($"{"Разом",-24}");
            double columnTotalsSum = 0;
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"{colTotals[j],9:F2}");
                columnTotalsSum += colTotals[j];
            }
            Console.WriteLine($"{grandTotal,11:F2}");

            Console.WriteLine($"Сума підсумків рядків: {rowTotalsSum:F2}");
            Console.WriteLine($"Сума підсумків стовпців: {columnTotalsSum:F2}");
            Console.WriteLine(Math.Abs(rowTotalsSum - columnTotalsSum) < 0.000001
                ? "Перевірка пройдена: підсумки рядків і стовпців збігаються."
                : "Помилка: підсумки рядків і стовпців не збігаються.");

            if (count == 0)
                Console.WriteLine("У сховищі немає записів — таблиця містить нульові значення.");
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