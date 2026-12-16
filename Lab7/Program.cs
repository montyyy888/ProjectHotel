using System;
using System.Globalization;
using System.Text;

namespace Hotel
{
    class Program
    {
        const double PricePerNight = 1200.0;  // ціна за ніч, грн
        const double DiscountPercent = 10.0;  // знижка, %
        const int Capacity = 100;             // місткість масивів
        const int CatCapacity = 20;           // місткість довідника

        // Сховище бронювань: паралельні масиви, запис i лежить під індексом i в кожному
        static string[] bookingNumbers = new string[Capacity];   // номер броні
        static string[] guests = new string[Capacity];           // прізвище гостя
        static int[] rooms = new int[Capacity];                  // номер кімнати
        static int[] categoryIds = new int[Capacity];            // код категорії (поки вводиться вручну)
        static DateTime[] arrivals = new DateTime[Capacity];     // дата заїзду
        static int[] nightCounts = new int[Capacity];            // кількість ночей
        static double[] nightPrices = new double[Capacity];      // ціна за ніч
        static bool[] paid = new bool[Capacity];                 // чи сплачено
        static int count = 0;                                    // скільки місць зайнято
        static int nextId = 1;                                   // лічильник номерів, окремо від count


        // Довідник категорій — друга сутність: ті самі паралельні масиви, тільки менше
        static int[] catIds = new int[CatCapacity];              // код категорії
        static string[] catNames = new string[CatCapacity];      // назва
        static bool[] catActive = new bool[CatCapacity];         // чи активна
        static int catCount = 0;                                 // скільки позицій у довіднику
        static int nextCatId = 1;                                // лічильник кодів, окремо від catCount

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.Unicode; // щоб читати кирилицю й емодзі
            CreateFirstAdmin();

            bool running = true;
            while (running)
            {
                // Поки ніхто не увійшов, доступні лише вхід і реєстрація
                if (currentUser == -1)
                {
                    PrintTitle("Готель: вхід");
                    Console.WriteLine("1 — увійти");
                    Console.WriteLine("2 — зареєструватися");
                    Console.WriteLine("0 — вихід");
                    Console.Write("Ваш вибір: ");
                    string start = (Console.ReadLine() ?? "").Trim();
                    Console.WriteLine();

                    switch (start)
                    {
                        case "1": currentUser = Login(); Pause(); break;
                        case "2": Register(); Pause(); break;
                        case "0": running = false; break;
                        default: Console.WriteLine("Немає такого пункту."); Pause(); break;
                    }
                    continue;
                }

                ShowMenu();
                string choice = (Console.ReadLine() ?? "").Trim();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": ShowBookings(); Pause(); break;
                    case "2": AddBooking(); Pause(); break;
                    case "3": SearchBookings(); Pause(); break;
                    case "4": EditBooking(); Pause(); break;
                    case "5": DeleteBooking(); Pause(); break;
                    case "6": ShowPivot(); Pause(); break;
                    case "7": ShowNotDone(); Pause(); break;
                    case "8": ShowNotDone(); Pause(); break;
                    case "9": ShowNotDone(); Pause(); break;
                    case "10": RunCategories(); break;
                    case "11": FillSample(); Pause(); break;
                    case "12": RunExercises(); break;
                    case "13": ShowSummary(); Pause(); break;
                    case "14": ChangePassword(); Pause(); break;
                    case "15": ShowCodes(); Pause(); break;
                    case "16": currentUser = -1; Console.Clear(); break;
                    case "0": running = false; break;
                    default:
                        Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
            Console.WriteLine("До побачення!");
        }

        static void ShowMenu()
        {
            PrintTitle("Готель (" + logins[currentUser] + ", " + roles[currentUser] + ")");
            Console.WriteLine("1 — показати всі записи");
            Console.WriteLine("3 — знайти за умовою");
            Console.WriteLine("6 — зведена таблиця");
            Console.WriteLine("14 — змінити пароль");
            Console.WriteLine("16 — вийти з облікового запису");
            if (IsAdmin())
            {
                Console.WriteLine("2 — додати запис");
                Console.WriteLine("4 — змінити запис");
                Console.WriteLine("5 — видалити запис");
                Console.WriteLine("7 — зберегти у файл");
                Console.WriteLine("8 — завантажити з файлу");
                Console.WriteLine("9 — експорт у CSV");
                Console.WriteLine("10 — довідник категорій");
                Console.WriteLine("11 — заповнити готовими записами");
                Console.WriteLine("12 — вправи попередніх робіт (лаб. 7–9)");
                Console.WriteLine("13 — підсумки");
                Console.WriteLine("15 — дослід із кодами символів");
            }
            Console.WriteLine("0 — вихід");
            Console.Write("Ваш вибір: ");
        }

        // Пункти, яких ще немає в проєкті
        static void ShowNotDone()
        {
            Console.WriteLine("Поки не зроблено.");
        }

        // Підменю: вправи лабораторних 7–9, які вже працювали
        static void RunExercises()
        {
            if (!RequireAdmin()) return;
            double[] priceList = new double[Capacity];   // ціни за ніч (лаб. 9)
            int priceCount = 0;                          // скільки місць зайнято

            bool inside = true;
            while (inside)
            {
                ShowExercisesMenu();

                string choice = (Console.ReadLine() ?? "").Trim();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": ShowAbout(); Pause(); break;
                    case "2": ShowCostTable(); Pause(); break;
                    case "3": ShowOccupancyTable(); Pause(); break;
                    case "4":
                        {
                            double newValue = ReadDouble("Введіть ціну за ніч (0–100000): ", 0, 100000);
                            AddValue(priceList, ref priceCount, newValue, Capacity);
                            Console.WriteLine("Записів тепер: " + priceCount);
                            Pause();
                            break;
                        }
                    case "5": ShowValues(priceList, priceCount); Pause(); break;
                    case "6": ShowStatistics(priceList, priceCount); Pause(); break;
                    case "7": DemoValueVsReference(); Pause(); break;
                    case "8":
                        {
                            int number = ReadInt("Номер для видалення (як у таблиці): ", 1, Capacity);
                            RemoveAt(priceList, ref priceCount, number - 1);
                            Pause();
                            break;
                        }
                    case "0": inside = false; break;
                    default:
                        Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
        }

        static void ShowExercisesMenu()
        {
            PrintTitle("Вправи попередніх робіт");
            Console.WriteLine("1 — довідка про програму");
            Console.WriteLine("2 — вартість проживання");
            Console.WriteLine("3 — завантаженість готелю по днях");
            Console.WriteLine("4 — додати значення (ціну за ніч)");
            Console.WriteLine("5 — показати всі значення");
            Console.WriteLine("6 — показати статистику");
            Console.WriteLine("7 — дослід: значення і посилання");
            Console.WriteLine("8 — видалити за номером");
            Console.WriteLine("0 — назад");
            Console.Write("Ваш вибір: ");
        }
        static void PrintTitle(string title)
        {
            Console.WriteLine("=== " + title + " ===");
        }
        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }
        static void ShowAbout()
        {
            Console.WriteLine("Тема: Готель");
            Console.WriteLine("Головна сутність: Бронювання");
            Console.WriteLine("Довідник: Категорія номера");
            Console.WriteLine();
            Console.WriteLine("Поля сутності «Бронювання»:");
            Console.WriteLine("- string   : номер броні");
            Console.WriteLine("- string   : прізвище гостя");
            Console.WriteLine("- int      : номер кімнати");
            Console.WriteLine("- int      : код категорії (з довідника)");
            Console.WriteLine("- DateTime : дата заїзду");
            Console.WriteLine("- int      : кількість ночей");
            Console.WriteLine("- double   : ціна за ніч");
            Console.WriteLine("- bool     : чи сплачено");
        }
        // Рахує вартість проживання, нічого не виводить
        static double CalculateCost(double nights, double pricePerNight)
        {
            return nights * pricePerNight;
        }

        // Рахує суму після знижки у відсотках
        static double ApplyDiscount(double total, double percent)
        {
            return total * (100.0 - percent) / 100.0;
        }
        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = (Console.ReadLine() ?? "").Trim();

                double value;
                // приймаємо і кому, і крапку
                bool ok = double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out value)
                       || double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);

                if (!ok)
                {
                    Console.WriteLine("Помилка! Це не число. Спробуйте ще раз.");
                }
                else if (!(value >= min && value <= max)) // так відсіюється і NaN
                {
                    Console.WriteLine("Помилка! Число має бути від " + min + " до " + max + ".");
                }
                else
                {
                    return value;
                }
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = (Console.ReadLine() ?? "").Trim();

                int value;
                if (!int.TryParse(text, out value))
                {
                    Console.WriteLine("Помилка! Потрібне ціле число. Спробуйте ще раз.");
                }
                else if (value < min || value > max)
                {
                    Console.WriteLine("Помилка! Число має бути від " + min + " до " + max + ".");
                }
                else
                {
                    return value;
                }
            }
        }
        static void ShowCostTable()
        {
            PrintTitle("Таблиця вартості проживання");
            double start = ReadDouble("Початок (ночей, 0,5–10): ", 0.5, 10.0);
            double end = ReadDouble("Кінець (ночей, не менше за початок, до 10): ", start, 10.0);
            double step = ReadDouble("Крок (ночей, 0,5–5): ", 0.5, 5.0);
            Console.WriteLine();

            PrintCostTable(start, end, step);
        }

        // Табулювання: вартість залежно від кількості ночей
        static void PrintCostTable(double start, double end, double step)
        {
            string discountHead = "Зі знижкою " + DiscountPercent + "%";
            Console.WriteLine($"{"Ночей",8}{"Вартість",12}{discountHead,18}");

            // 1e-9 додаємо, щоб остання стрічка не зникла через похибку double
            for (double days = start; days <= end + 1e-9; days += step)
            {
                double total = CalculateCost(days, PricePerNight);
                double withDiscount = ApplyDiscount(total, DiscountPercent);
                Console.WriteLine($"{days,8:F1}{total,12:F2}{withDiscount,18:F2}");
            }
        }
        static void ShowOccupancyTable()
        {
            PrintTitle("Зведена таблиця завантаженості");

            int rows = ReadInt("Введіть кількість категорій (рядків, 1–20): ", 1, 20);
            int cols = ReadInt("Введіть кількість днів (стовпців, 1–10): ", 1, 10);
            Console.WriteLine();

            PrintOccupancyTable(rows, cols);
        }

        // Умовна кількість зайнятих номерів категорії в певний день
        static int CalculateOccupied(int category, int day)
        {
            return category * day;
        }
        // Сума по стовпцю: скільки номерів зайнято в день col по всіх категоріях
        static int CalculateColumnSum(int rows, int col)
        {
            int sum = 0;
            for (int i = 1; i <= rows; i++)
            {
                sum += CalculateOccupied(i, col);
            }
            return sum;
        }

        // Шапка таблиці завантаженості
        static void PrintOccupancyHeader(int cols)
        {
            Console.Write($"{"Категорія",-12}");
            for (int j = 1; j <= cols; j++)
            {
                string head = "День " + j;
                Console.Write($"{head,8}");
            }
            Console.WriteLine($"{"Разом",8}");
        }

        static void PrintOccupancyTable(int rows, int cols)
        {
            PrintOccupancyHeader(cols);

            int grandTotal = 0;

            // Зовнішній цикл — рядки (категорії)
            for (int i = 1; i <= rows; i++)
            {
                string name = "Кат. " + i;
                Console.Write($"{name,-12}");

                int rowSum = 0; // обнуляється для кожного рядка

                // Внутрішній цикл — стовпці (дні)
                for (int j = 1; j <= cols; j++)
                {
                    int val = CalculateOccupied(i, j);
                    rowSum += val;
                    Console.Write($"{val,8}");
                }

                Console.WriteLine($"{rowSum,8}");
                grandTotal += rowSum;
            }

            PrintOccupancyTotals(rows, cols, grandTotal);
        }

        // Рядок підсумків по стовпцях
        static void PrintOccupancyTotals(int rows, int cols, int grandTotal)
        {
            Console.Write($"{"Разом",-12}");
            for (int j = 1; j <= cols; j++)
            {
                int colSum = CalculateColumnSum(rows, j);
                Console.Write($"{colSum,8}");
            }
            Console.WriteLine($"{grandTotal,8}");
        }

        // Додає значення в кінець масиву; лічильник змінюється через ref
        static void AddValue(double[] values, ref int count, double newValue, int capacity)
        {
            if (count == capacity)
            {
                Console.WriteLine("Місця більше немає.");
                return;
            }
            values[count] = newValue;
            count++;
        }

        // Виводить значення до count таблицею, з клавіатури нічого не читає
        static void ShowValues(double[] values, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Набір порожній.");
                return;
            }

            Console.WriteLine($"{"№",4}{"Ціна, грн",14}");
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{i + 1,4}{values[i],14:F2}");
            }
            Console.WriteLine("Записів: " + count);
        }

        // Повертає найбільше значення та його номер через два out-параметри
        static void FindMax(double[] values, int count, out double max, out int maxNumber)
        {
            if (count == 0)
            {
                max = 0;
                maxNumber = 0; // 0 означає «немає»
                return;
            }

            max = values[0];
            maxNumber = 1;
            for (int i = 1; i < count; i++)
            {
                if (values[i] > max)
                {
                    max = values[i];
                    maxNumber = i + 1;
                }
            }
        }

        // Повертає суму та середнє через два out-параметри
        static void Statistics(double[] values, int count, out double sum, out double average)
        {
            sum = 0;
            for (int i = 0; i < count; i++)
            {
                sum += values[i];
            }
            average = count > 0 ? sum / count : 0;
        }

        static void ShowStatistics(double[] values, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Набір порожній, статистики немає.");
                return;
            }

            Statistics(values, count, out double sum, out double average);
            FindMax(values, count, out double max, out int maxNumber);

            Console.WriteLine("Записів: " + count);
            Console.WriteLine($"Сума: {sum:F2} грн");
            Console.WriteLine($"Середня ціна: {average:F2} грн");
            Console.WriteLine($"Найбільша ціна: {max:F2} грн (№ {maxNumber})");
        }

        // Значиме передається копією: зміна видна тільки всередині
        static void IncreasePrice(int price)
        {
            price = price + 100;
        }

        // Масив передається посиланням: змінюється той самий масив
        static void IncreaseFirstPrice(double[] prices)
        {
            prices[0] = prices[0] + 100;
        }

        static void DemoValueVsReference()
        {
            PrintTitle("Дослід: значення і посилання");

            int price = 50;
            double[] prices = { 50, 70, 90 };

            Console.WriteLine("До виклику:    price = " + price + ", prices[0] = " + prices[0]);
            IncreasePrice(price);
            IncreaseFirstPrice(prices);
            Console.WriteLine("Після виклику: price = " + price + ", prices[0] = " + prices[0]);

            Console.WriteLine();
            Console.WriteLine("price не змінився: метод отримав копію значення.");
            Console.WriteLine("prices[0] змінився: метод отримав адресу того самого масиву.");
        }

        // Видаляє елемент і зсуває решту вліво; лічильник змінюється через ref
        static void RemoveAt(double[] values, ref int count, int index)
        {
            if (index < 0 || index >= count)
            {
                Console.WriteLine("Помилка! Немає елемента з таким номером.");
                return;
            }

            for (int i = index; i < count - 1; i++)
            {
                values[i] = values[i + 1];
            }
            count--;
            values[count] = 0; // звільнене місце обнуляємо
            Console.WriteLine("Елемент видалено.");
        }

        // Питає рядок, доки його довжина після Trim не потрапить у межі
        static string ReadText(string prompt, int minLength, int maxLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = Normalize(Console.ReadLine());

                if (text.Length >= minLength && text.Length <= maxLength)

                {
                    return text;
                }
                Console.WriteLine("Помилка! Потрібно від " + minLength + " до " + maxLength + " символів.");
            }
        }

        // Питає дату у форматі дд.мм.рррр, доки вона не буде існуючою
        static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = (Console.ReadLine() ?? "").Trim();

                if (DateTime.TryParseExact(text, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                {
                    return date;
                }
                Console.WriteLine("Помилка! Потрібна існуюча дата у форматі дд.мм.рррр.");
            }
        }

        // Питає так/ні, повертає true для «так»
        static bool ReadYesNo(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = (Console.ReadLine() ?? "").Trim().ToLower();

                if (text == "так")
                {
                    return true;
                }
                if (text == "ні")
                {
                    return false;
                }
                Console.WriteLine("Помилка! Введіть «так» або «ні».");
            }
        }


        // Єдине місце, де запис потрапляє в усі масиви; false, якщо сховище заповнене
        static bool StoreBooking(string guest, int room, int categoryId, DateTime arrival, int nightCount, double price, bool isPaid)
        {
            if (count == Capacity)
            {
                return false;
            }

            bookingNumbers[count] = "BR-" + nextId.ToString("D3"); // номер призначає програма
            guests[count] = guest;
            rooms[count] = room;
            categoryIds[count] = categoryId;
            arrivals[count] = arrival;
            nightCounts[count] = nightCount;
            nightPrices[count] = price;
            paid[count] = isPaid;
            count++;
            nextId++;
            return true;
        }

        // Збирає всі поля з перевіркою й додає бронювання
        static void AddBooking()
        {
            if (!RequireAdmin()) return;
            if (count == Capacity)
            {
                Console.WriteLine("Сховище заповнене, видаліть щось зайве.");
                return;
            }

            // Без активних категорій запис додати не можна
            if (CountActiveCategories() == 0)
            {
                Console.WriteLine("Немає активних категорій. Спершу додайте їх (пункт 10).");
                return;
            }

            // Спершу збираємо всі значення в локальні змінні...
            string guest = ReadName("Прізвище гостя (2–30 символів): ", 2, 30);
            int room = ReadInt("Номер кімнати (1–999): ", 1, 999);
            int categoryId = SelectCategory();
            DateTime arrival = ReadDate("Дата заїзду (дд.мм.рррр): ");
            int nightCount = ReadInt("Кількість ночей (1–365): ", 1, 365);
            double price = ReadDouble("Ціна за ніч, грн (0–100000): ", 0, 100000);
            bool isPaid = ReadYesNo("Чи сплачено (так/ні): ");

            // ...і лише потім записуємо в масиви
            StoreBooking(guest, room, categoryId, arrival, nightCount, price, isPaid);
            Console.WriteLine("Додано бронь " + bookingNumbers[count - 1] + ".");
        }

        // Шапка таблиці бронювань
        static void PrintBookingsHeader()
        {
            Console.WriteLine($"{"Бронь",-9}{"Гість",-16}{"Кімн.",6}{" Категорія",-13}{"Заїзд",12}{"Ночей",7}{"Ціна/ніч",11}{"Сплачено",10}");
        }

        // Один рядок таблиці: запис з індексом i
        static void PrintBookingRow(int i)
        {
            string date = arrivals[i].ToString("dd.MM.yyyy");
            string mark = paid[i] ? "так" : "ні";
            string category = CategoryName(categoryIds[i]); // код у назву
            string guestCell = Fit(guests[i], 16);          // довге прізвище обрізається
            string categoryCell = " " + Fit(category, 12);  // пробіл зліва відділяє від кімнати
            Console.WriteLine($"{bookingNumbers[i],-9}{guestCell}{rooms[i],6}{categoryCell}{date,12}{nightCounts[i],7}{nightPrices[i],11:F2}{mark,10}");
        }
        // Виводить усі бронювання таблицею; підсумок рахує окремий метод
        static void ShowBookings()
        {
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            PrintBookingsHeader();
            for (int i = 0; i < count; i++)
            {
                PrintBookingRow(i);
            }

            Console.WriteLine($"\nЗаписів: {count}.");
            double due = CalculateAmountDue(nightPrices, nightCounts, paid, count);
            Console.WriteLine($"Сума до сплати: {due:F2} грн");
        }

        // Сума до сплати: ціна за ніч × ночі для неоплачених броней; нічого не виводить
        static double CalculateAmountDue(double[] priceList, int[] nightList, bool[] paidList, int itemCount)
        {
            double sum = 0;
            for (int i = 0; i < itemCount; i++)
            {
                if (!paidList[i])
                {
                    sum += priceList[i] * nightList[i];
                }
            }
            return sum; // порожнє сховище дає 0, ділення тут немає
        }

        // Заповнює сховище готовими записами без запитань
        static void FillSample()
        {
            if (!RequireAdmin()) return;
            string[] sampleGuests = { "Коваленко", "Шевченко", "Мельник", "Бондаренко", "Ткаченко", "Олійник" };
            int[] sampleRooms = { 101, 205, 312, 104, 220, 401 };
            int[] sampleCategories = { 1, 2, 3, 1, 2, 4 };
            DateTime[] sampleDates =
            {
                new DateTime(2026, 12, 3), new DateTime(2026, 12, 5), new DateTime(2026, 12, 7),
                new DateTime(2026, 12, 10), new DateTime(2026, 12, 12), new DateTime(2026, 12, 15)
            };
            int[] sampleNights = { 3, 2, 5, 1, 4, 7 };
            double[] samplePrices = { 1200.0, 1800.0, 2500.0, 1200.0, 1800.0, 3500.0 };
            bool[] samplePaid = { true, false, false, true, false, true };

            // Довідник порожній — створюємо 4 категорії, щоб у готових записів було що показувати
            if (catCount == 0)
            {
                StoreCategory("Стандарт");
                StoreCategory("Комфорт");
                StoreCategory("Люкс");
                StoreCategory("Сімейний");
                Console.WriteLine("Довідник був порожній: додано 4 категорії.");
            }
            // Усі категорії вимкнені — готовим записам не було б що показувати
            if (CountActiveCategories() == 0)
            {
                Console.WriteLine("Немає активних категорій, готові записи не додано.");
                return;
            }
            int before = count;
            for (int i = 0; i < sampleGuests.Length; i++)
            {
                bool stored = StoreBooking(sampleGuests[i], sampleRooms[i], ActiveCategoryId(sampleCategories[i] - 1),
                           sampleDates[i], sampleNights[i], samplePrices[i], samplePaid[i]);
                if (!stored)
                {
                    Console.WriteLine("Сховище заповнене.");
                    break;
                }
            }
            Console.WriteLine("Додано готових записів: " + (count - before));
        }

        // Меню пошуку: питає поле й викликає відповідний метод
        static void SearchBookings()
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            Console.WriteLine("Шукати за:");
            Console.WriteLine("1 — частиною прізвища гостя");
            Console.WriteLine("2 — діапазоном ціни за ніч");
            Console.WriteLine("3 — будь-яким текстовим полем (номер броні, прізвище, категорія)");
            int mode = ReadInt("Ваш вибір: ", 1, 3);

            if (mode == 1)
            {
                string query = ReadText("Частина прізвища (регістр не важливий): ", 1, 30); // запит нормалізується так само
                SearchByGuest(query);
            }
            else if (mode == 2)
            {
                double low = ReadDouble("Ціна від, грн (0–100000): ", 0, 100000);
                double high = ReadDouble("Ціна до, грн (не менше, ніж «від»): ", low, 100000); // нижня межа не більша за верхню
                SearchByPrice(low, high);
            }
            else
            {
                string query = ReadText("Запит (шукаємо в номері броні, прізвищі й категорії): ", 1, 30);
                bool startsOnly = ReadInt("Шукати: 1 — будь-де в рядку, 2 — тільки з початку значення: ", 1, 2) == 2;
                SearchAnywhere(query, startsOnly);
            }
        }

        // Виводить усі бронювання, де прізвище містить query, і скільки їх знайшлося
        static void SearchByGuest(string query)
        {
            int found = 0;
            for (int i = 0; i < count; i++)
            {
                if (guests[i].IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0) // регістр не важливий
                {
                    if (found == 0)
                    {
                        PrintBookingsHeader();
                    }
                    PrintBookingRow(i);
                    found++;
                }
            }

            if (found == 0)
            {
                Console.WriteLine("Нічого не знайдено.");
            }
            else
            {
                Console.WriteLine("Знайдено: " + found + ".");
            }
        }

        // Виводить усі бронювання з ціною за ніч у межах [low; high] і скільки їх знайшлося
        static void SearchByPrice(double low, double high)
        {
            int found = 0;
            for (int i = 0; i < count; i++)
            {
                if (nightPrices[i] >= low && nightPrices[i] <= high)
                {
                    if (found == 0)
                    {
                        PrintBookingsHeader();
                    }
                    PrintBookingRow(i);
                    found++;
                }
            }

            if (found == 0)
            {
                Console.WriteLine("Нічого не знайдено.");
            }
            else
            {
                Console.WriteLine("Знайдено: " + found + ".");
            }
        }

        // Лінійний пошук: повертає індекс броні з номером BR-xxx або -1
        static int FindIndexByNumber(string[] numberList, int itemCount, int number)
        {
            string wanted = "BR-" + number.ToString("D3");
            for (int i = 0; i < itemCount; i++)
            {
                if (numberList[i] == wanted)
                {
                    return i; // знайшли — виходимо одразу
                }
            }
            return -1; // дійшли до кінця, нічого немає
        }

        // Далі п'ять методів введення: порожній Enter лишає поточне значення

        static string ReadTextKeep(string prompt, string current, int minLength, int maxLength)
        {
            while (true)
            {
                Console.Write(prompt + " [" + current + "]: ");
                string text = Normalize(Console.ReadLine());

                if (text.Length == 0)
                {
                    return current;
                }
                if (text.Length < minLength || text.Length > maxLength)
                {
                    Console.WriteLine("Помилка! Потрібно від " + minLength + " до " + maxLength + " символів.");
                }
                else if (!IsValidName(text))
                {
                    Console.WriteLine("Помилка! Лише літери, пробіли, дефіси й апострофи, щонайменше дві літери.");
                }

                else
                {
                    return text;
                }
            }
        }

        static int ReadIntKeep(string prompt, int current, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt + " [" + current + "]: ");
                string text = (Console.ReadLine() ?? "").Trim();

                if (text.Length == 0)
                {
                    return current;
                }

                int value;
                if (!int.TryParse(text, out value))
                {
                    Console.WriteLine("Помилка! Потрібне ціле число. Спробуйте ще раз.");
                }
                else if (value < min || value > max)
                {
                    Console.WriteLine("Помилка! Число має бути від " + min + " до " + max + ".");
                }
                else
                {
                    return value;
                }
            }
        }

        static double ReadDoubleKeep(string prompt, double current, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt + " [" + current.ToString("F2") + "]: ");
                string text = (Console.ReadLine() ?? "").Trim();

                if (text.Length == 0)
                {
                    return current;
                }

                double value;
                bool ok = double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out value)
                       || double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);

                if (!ok)
                {
                    Console.WriteLine("Помилка! Це не число. Спробуйте ще раз.");
                }
                else if (!(value >= min && value <= max))
                {
                    Console.WriteLine("Помилка! Число має бути від " + min + " до " + max + ".");
                }
                else
                {
                    return value;
                }
            }
        }

        static DateTime ReadDateKeep(string prompt, DateTime current)
        {
            while (true)
            {
                Console.Write(prompt + " [" + current.ToString("dd.MM.yyyy") + "]: ");
                string text = (Console.ReadLine() ?? "").Trim();

                if (text.Length == 0)
                {
                    return current;
                }
                if (DateTime.TryParseExact(text, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                {
                    return date;
                }
                Console.WriteLine("Помилка! Потрібна існуюча дата у форматі дд.мм.рррр.");
            }
        }

        static bool ReadYesNoKeep(string prompt, bool current)
        {
            while (true)
            {
                Console.Write(prompt + " [" + (current ? "так" : "ні") + "]: ");
                string text = (Console.ReadLine() ?? "").Trim().ToLower();

                if (text.Length == 0)
                {
                    return current;
                }
                if (text == "так")
                {
                    return true;
                }
                if (text == "ні")
                {
                    return false;
                }
                Console.WriteLine("Помилка! Введіть «так» або «ні».");
            }
        }

        // Зміна запису за номером; номер броні не редагується
        static void EditBooking()
        {
            if (!RequireAdmin()) return;
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            int number = ReadInt("Номер броні (число з BR-xxx): ", 1, 100000);
            int index = FindIndexByNumber(bookingNumbers, count, number);
            if (index == -1)
            {
                Console.WriteLine("Броні BR-" + number.ToString("D3") + " немає.");
                return;
            }

            Console.WriteLine("Змінюємо бронь " + bookingNumbers[index] + ". Порожній Enter лишає значення.");
            guests[index] = ReadTextKeep("Прізвище гостя (2–30 символів)", guests[index], 2, 30);
            rooms[index] = ReadIntKeep("Номер кімнати (1–999)", rooms[index], 1, 999);
            categoryIds[index] = SelectCategoryKeep(categoryIds[index]);
            arrivals[index] = ReadDateKeep("Дата заїзду (дд.мм.рррр)", arrivals[index]);
            nightCounts[index] = ReadIntKeep("Кількість ночей (1–365)", nightCounts[index], 1, 365);
            nightPrices[index] = ReadDoubleKeep("Ціна за ніч, грн (0–100000)", nightPrices[index], 0, 100000);
            paid[index] = ReadYesNoKeep("Чи сплачено (так/ні)", paid[index]);
            Console.WriteLine("Бронь " + bookingNumbers[index] + " змінено.");
        }

        // Видалення за номером: три перевірки, підтвердження, зсув усіх масивів, count--
        static void DeleteBooking()
        {
            if (!RequireAdmin()) return;
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            int number = ReadInt("Номер броні (число з BR-xxx): ", 1, 100000);
            int index = FindIndexByNumber(bookingNumbers, count, number);
            if (index == -1)
            {
                Console.WriteLine("Броні BR-" + number.ToString("D3") + " немає.");
                return;
            }

            string removed = bookingNumbers[index]; // запам'ятовуємо до зсуву
            if (!ReadYesNo("Видалити бронь " + removed + " (" + guests[index] + ")? (так/ні): "))
            {
                Console.WriteLine("Скасовано.");
                return;
            }

            // Зсуваємо ВСІ паралельні масиви в одному циклі; до count - 1, бо береться i + 1
            for (int i = index; i < count - 1; i++)
            {
                bookingNumbers[i] = bookingNumbers[i + 1];
                guests[i] = guests[i + 1];
                rooms[i] = rooms[i + 1];
                categoryIds[i] = categoryIds[i + 1];
                arrivals[i] = arrivals[i + 1];
                nightCounts[i] = nightCounts[i + 1];
                nightPrices[i] = nightPrices[i + 1];
                paid[i] = paid[i + 1];
            }
            count--; // nextId не зменшуємо: номери не повторюються
            Console.WriteLine("Бронь " + removed + " видалено. Лишилося записів: " + count + ".");
        }

        // Підсумки за один прохід; кожна величина повертається через out, нічого не виводить
        static void CalculateSummary(double[] priceList, int[] nightList, bool[] paidList, int itemCount,
                                     out double amountDue, out double maxPrice, out int maxIndex,
                                     out double minPrice, out int minIndex, out double average)
        {
            amountDue = 0;
            maxPrice = 0;
            maxIndex = -1;
            minPrice = 0;
            minIndex = -1;
            average = 0;

            if (itemCount == 0)
            {
                return; // порожнє сховище: звертатися до priceList[0] і ділити на itemCount не можна
            }

            maxPrice = priceList[0]; // початок з першого елемента, а не з нуля
            maxIndex = 0;
            minPrice = priceList[0];
            minIndex = 0;
            double priceSum = 0;

            for (int i = 0; i < itemCount; i++)
            {
                priceSum += priceList[i];

                if (priceList[i] > maxPrice)
                {
                    maxPrice = priceList[i];
                    maxIndex = i;
                }
                if (priceList[i] < minPrice)
                {
                    minPrice = priceList[i];
                    minIndex = i;
                }
                if (!paidList[i])
                {
                    amountDue += priceList[i] * nightList[i];
                }
            }

            average = priceSum / itemCount; // itemCount > 0 гарантовано перевіркою вище
        }

        // Виводить підсумки; порожнє сховище дає повідомлення, а не NaN
        static void ShowSummary()
        {
            if (!RequireAdmin()) return;
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє, підсумків немає.");
                return;
            }

            CalculateSummary(nightPrices, nightCounts, paid, count,
                             out double amountDue, out double maxPrice, out int maxIndex,
                             out double minPrice, out int minIndex, out double average);

            Console.WriteLine("Записів: " + count);
            Console.WriteLine($"Сума до сплати: {amountDue:F2} грн");
            Console.WriteLine($"Найбільша ціна за ніч: {maxPrice:F2} грн (бронь {bookingNumbers[maxIndex]})");
            Console.WriteLine($"Найменша ціна за ніч: {minPrice:F2} грн (бронь {bookingNumbers[minIndex]})");
            Console.WriteLine($"Середня ціна за ніч: {average:F2} грн");
        }

        // Позиція довідника за кодом: індекс або -1
        static int CategoryIndex(int id)
        {
            for (int i = 0; i < catCount; i++)
            {
                if (catIds[i] == id)
                {
                    return i;
                }
            }
            return -1;
        }

        // Код у назву; нічого не падає, якщо код вказує на неіснуючу позицію
        static string CategoryName(int id)
        {
            int index = CategoryIndex(id);
            if (index >= 0)
            {
                return catNames[index];
            }
            return "(невідома)";
        }

        // Скільки в довіднику активних позицій
        static int CountActiveCategories()
        {
            int active = 0;
            for (int i = 0; i < catCount; i++)
            {
                if (catActive[i])
                {
                    active++;
                }
            }
            return active;
        }

        // Єдине місце, де позиція потрапляє в довідник;
        // false, якщо довідник заповнений або така назва вже є (регістр не враховується)
        static bool StoreCategory(string name)
        {
            if (catCount == CatCapacity)
            {
                return false;
            }
            for (int i = 0; i < catCount; i++)
            {
                if (catNames[i].ToLower() == name.ToLower())
                {
                    return false;
                }
            }

            catIds[catCount] = nextCatId;
            catNames[catCount] = name;
            catActive[catCount] = true;
            catCount++;
            nextCatId++;
            return true;
        }

        static void AddCategory()
        {
            if (!RequireAdmin()) return;
            if (catCount == CatCapacity)
            {
                Console.WriteLine("Довідник заповнений.");
                return;
            }

            string name = ReadName("Назва категорії (2–30 символів): ", 2, 30);
            if (StoreCategory(name))
            {
                Console.WriteLine("Додано категорію «" + name + "» з кодом " + catIds[catCount - 1] + ".");
            }
            else
            {
                Console.WriteLine("Така категорія вже є.");
            }
        }

        // Усі позиції довідника, у тому числі вимкнені
        static void ShowCategories()
        {
            if (catCount == 0)
            {
                Console.WriteLine("Довідник порожній.");
                return;
            }

            Console.WriteLine($"{"Код",5}  {"Назва",-12}{"Активна",8}");
            for (int i = 0; i < catCount; i++)
            {
                string mark = catActive[i] ? "так" : "ні";
                string nameCell = Fit(catNames[i], 12); // довга назва не ламає стовпці
                Console.WriteLine($"{catIds[i],5}  {nameCell}{mark,8}");
            }
        }

        // Позицію не видаляють, а вимикають (або вмикають назад): старі записи лишаються читабельними
        static void ToggleCategory()
        {
            if (!RequireAdmin()) return;
            if (catCount == 0)
            {
                Console.WriteLine("Довідник порожній.");
                return;
            }

            ShowCategories();
            int id = ReadInt("Код категорії: ", 1, 100000);
            int index = CategoryIndex(id);
            if (index == -1)
            {
                Console.WriteLine("Категорії з кодом " + id + " немає.");
                return;
            }

            catActive[index] = !catActive[index];
            Console.WriteLine("Категорія «" + catNames[index] + "» тепер " + (catActive[index] ? "активна." : "вимкнена."));
        }

        // Підменю довідника
        static void RunCategories()
        {
            if (!RequireAdmin()) return;
            bool inside = true;
            while (inside)
            {
                ShowCategoriesMenu();

                string choice = (Console.ReadLine() ?? "").Trim();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": ShowCategories(); Pause(); break;
                    case "2": AddCategory(); Pause(); break;
                    case "3": ToggleCategory(); Pause(); break;
                    case "0": inside = false; break;
                    default:
                        Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
        }

        static void ShowCategoriesMenu()
        {
            PrintTitle("Довідник категорій");
            Console.WriteLine("1 — показати всі позиції");
            Console.WriteLine("2 — додати категорію");
            Console.WriteLine("3 — вимкнути або увімкнути");
            Console.WriteLine("0 — назад");
            Console.Write("Ваш вибір: ");
        }

        // Вибір категорії при додаванні запису: показуємо лише активні, код перевіряємо
        static int SelectCategory()
        {
            Console.WriteLine("Активні категорії:");
            PrintActiveCategories();
            while (true)
            {
                int id = ReadInt("Код категорії: ", 1, 100000);
                int index = CategoryIndex(id);
                if (index >= 0 && catActive[index])
                {
                    return id;
                }
                Console.WriteLine("Помилка! Такої активної категорії немає.");
            }
        }

        // Те саме при зміні запису: порожній Enter лишає поточну категорію, навіть якщо її вимкнено
        static int SelectCategoryKeep(int current)
        {
            Console.WriteLine("Активні категорії:");
            PrintActiveCategories();
            while (true)
            {
                Console.Write("Код категорії [" + CategoryName(current) + "]: ");
                string text = (Console.ReadLine() ?? "").Trim();

                if (text.Length == 0)
                {
                    return current;
                }

                int id;
                if (!int.TryParse(text, out id))
                {
                    Console.WriteLine("Помилка! Потрібне ціле число. Спробуйте ще раз.");
                }
                else
                {
                    int index = CategoryIndex(id);
                    if (index >= 0 && catActive[index])
                    {
                        return id;
                    }
                    Console.WriteLine("Помилка! Такої активної категорії немає.");
                }
            }
        }

        static void PrintActiveCategories()
        {
            for (int i = 0; i < catCount; i++)
            {
                if (catActive[i])
                {
                    Console.WriteLine("  " + catIds[i] + " — " + catNames[i]);
                }
            }
        }

        // Код n-ї активної категорії (по колу): готові записи завжди мають чинну категорію
        static int ActiveCategoryId(int n)
        {
            int target = n % CountActiveCategories();
            int seen = 0;
            for (int i = 0; i < catCount; i++)
            {
                if (catActive[i])
                {
                    if (seen == target)
                    {
                        return catIds[i];
                    }
                    seen++;
                }
            }
            return -1;
        }

        // Зведена таблиця: питає, що показувати в комірках, будує сітку й виводить її
        static void ShowPivot()
        {
            if (catCount == 0)
            {
                Console.WriteLine("Довідник порожній, зведену таблицю побудувати неможливо.");
                return;
            }
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            Console.WriteLine("Що показувати в комірках:");
            Console.WriteLine("1 — кількість записів");
            Console.WriteLine("2 — суму вартості проживання (ціна × ночі), грн");
            bool sumMode = ReadInt("Ваш вибір: ", 1, 2) == 2;

            double[,] grid = BuildGrid(sumMode);
            Console.WriteLine();
            PrintPivot(grid, sumMode);
        }

        // Лише рахує й повертає сітку: рядки — позиції довідника, стовпці — місяці заїзду.
        // Один метод для обох режимів: параметр sumMode обирає, що додавати в комірку
        static double[,] BuildGrid(bool sumMode)
        {
            double[,] grid = new double[catCount, 12];
            for (int k = 0; k < count; k++)
            {
                int row = CategoryIndex(categoryIds[k]); // позиція категорії в довіднику
                int col = arrivals[k].Month - 1;         // місяць 1..12 → індекс 0..11

                if (row >= 0)
                {
                    if (sumMode)
                    {
                        grid[row, col] += nightPrices[k] * nightCounts[k];
                    }
                    else
                    {
                        grid[row, col]++;
                    }
                }
            }
            return grid;
        }

        // Виводить сітку з підсумком рядка, підсумками стовпців і загальним підсумком в куті
        static void PrintPivot(double[,] grid, bool sumMode)
        {
            int rows = grid.GetLength(0); // а не grid.Length: це кількість усіх комірок
            int cols = grid.GetLength(1);
            string[] months = { "Січ", "Лют", "Бер", "Кві", "Тра", "Чер", "Лип", "Сер", "Вер", "Жов", "Лис", "Гру" };

            Console.WriteLine(sumMode
                ? "Сума вартості проживання, грн (округлено), за місяцем заїзду"
                : "Кількість записів за місяцем заїзду");

            Console.Write($"{"Категорія",-11}");
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"{months[j],7}");
            }
            Console.WriteLine($"{"Разом",10}");

            double[] colTotals = new double[cols]; // накопичуються через усю таблицю
            double grandTotal = 0;
            double rowTotalsSum = 0;               // для перевірки

            for (int i = 0; i < rows; i++)
            {
                string name = Fit(catNames[i], 11).TrimEnd(); // довга назва обрізається
                if (!catActive[i])
                {
                    name = Fit(catNames[i], 10).TrimEnd() + "*"; // позначка вимкненої категорії
                }
                Console.Write($"{name,-11}");

                double rowTotal = 0; // оголошено всередині: свій для кожного рядка
                for (int j = 0; j < cols; j++)
                {
                    rowTotal += grid[i, j];
                    colTotals[j] += grid[i, j];
                    Console.Write($"{grid[i, j],7:F0}");
                }
                Console.WriteLine($"{rowTotal,10:F0}"); // після внутрішнього циклу

                grandTotal += rowTotal;
                rowTotalsSum += rowTotal;
            }

            Console.Write($"{"Разом",-11}");
            double colTotalsSum = 0;
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"{colTotals[j],7:F0}");
                colTotalsSum += colTotals[j];
            }
            Console.WriteLine($"{grandTotal,10:F0}");

            Console.WriteLine("* — категорію вимкнено");
            Console.WriteLine();

            bool same = Math.Abs(rowTotalsSum - colTotalsSum) < 0.000001;
            Console.WriteLine($"Перевірка: сума підсумків рядків = {rowTotalsSum:F2}, сума підсумків стовпців = {colTotalsSum:F2} — "
                              + (same ? "збіглися." : "НЕ збіглися!"));
        }

        // Нормалізація введення: обрізає краї й стискає подвійні пробіли всередині
        static string Normalize(string input)
        {
            if (input == null)
            {
                return ""; // Ctrl+Z у консолі дає null
            }

            string result = input.Trim(); // Trim повертає НОВИЙ рядок, тому присвоюємо
            while (result.Contains("  "))
            {
                // за один прохід «а␣␣␣б» стає «а␣␣б», тому потрібен цикл
                result = result.Replace("  ", " ");
            }
            return result;
        }

        // Перевірка за змістом: літери, пробіли, дефіси й апострофи, щонайменше дві літери
        static bool IsValidName(string value)
        {
            int letters = 0;
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i]; // char порівнюємо з одинарними лапками
                if (char.IsLetter(c))
                {
                    letters++;
                }
                else if (c != ' ' && c != '-' && c != '\'' && c != '’')
                {
                    return false; // цифра чи службовий символ
                }
            }
            return letters >= 2;
        }

        // Питає прізвище або назву: нормалізує, перевіряє довжину й зміст
        static string ReadName(string prompt, int minLength, int maxLength)
        {
            while (true)
            {
                string value = ReadText(prompt, minLength, maxLength); // уже нормалізовано
                if (IsValidName(value))
                {
                    return value;
                }
                Console.WriteLine("Помилка! Лише літери, пробіли, дефіси й апострофи, щонайменше дві літери.");
            }
        }

        // Обрізає задовге значення з «…» і доповнює коротке пробілами до потрібної ширини
        static string Fit(string value, int width)
        {
            if (value.Length <= width)
            {
                return value.PadRight(width);
            }
            return value.Substring(0, width - 1) + "…"; // «…» — один символ, тому width - 1
        }

        // Чи збігається значення із запитом: будь-де в рядку або тільки з початку; регістр не важливий
        static bool Matches(string value, string query, bool startsOnly)
        {
            if (startsOnly)
            {
                return value.StartsWith(query, StringComparison.OrdinalIgnoreCase);
            }
            return value.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        // Додає назву поля до переліку через кому
        static string AppendField(string list, string field)
        {
            if (list.Length == 0)
            {
                return field;
            }
            return list + ", " + field;
        }

        // Пошук в усіх текстових полях; під кожним результатом — у яких саме полях збіг
        static void SearchAnywhere(string query, bool startsOnly)
        {
            int found = 0;
            for (int i = 0; i < count; i++)
            {
                string fieldsFound = "";
                if (Matches(bookingNumbers[i], query, startsOnly))
                {
                    fieldsFound = AppendField(fieldsFound, "номер броні");
                }
                if (Matches(guests[i], query, startsOnly))
                {
                    fieldsFound = AppendField(fieldsFound, "прізвище");
                }
                if (Matches(CategoryName(categoryIds[i]), query, startsOnly))
                {
                    fieldsFound = AppendField(fieldsFound, "категорія");
                }

                if (fieldsFound.Length > 0)
                {
                    if (found == 0)
                    {
                        PrintBookingsHeader();
                    }
                    PrintBookingRow(i);
                    Console.WriteLine("          збіг у полі: " + fieldsFound);
                    found++;
                }
            }

            if (found == 0)
            {
                Console.WriteLine("За запитом «" + query + "» нічого не знайдено.");
            }
            else
            {
                Console.WriteLine("Знайдено записів: " + found + ".");
            }
        }
        // ===== Користувачі =====
        const int UserCapacity = 50;
        static int[] userIds = new int[UserCapacity];
        static string[] logins = new string[UserCapacity];
        static int[] hashes = new int[UserCapacity];          // відбитки, а не паролі
        static string[] fullNames = new string[UserCapacity];
        static string[] roles = new string[UserCapacity];
        static bool[] userActive = new bool[UserCapacity];
        static int userCount = 0;
        static int nextUserId = 1;
        static int currentUser = -1;                          // -1 означає, що ніхто не увійшов

        // Рахує відбиток пароля з кодів символів
        static int PasswordHash(string password)
        {
            int hash = 7;
            for (int i = 0; i < password.Length; i++)
            {
                hash = hash * 31 + (int)password[i];
            }
            return hash;
        }

        // Читає пароль, показуючи зірочки замість символів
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

        // Єдине місце, де користувач потрапляє в масиви
        static void StoreUser(string login, string password, string fullName, string role)
        {
            userIds[userCount] = nextUserId;
            logins[userCount] = login;
            hashes[userCount] = PasswordHash(password);
            fullNames[userCount] = fullName;
            roles[userCount] = role;
            userActive[userCount] = true;
            userCount++;
            nextUserId++;
        }

        // Перший адміністратор створюється лише в порожньому сховищі
        static void CreateFirstAdmin()
        {
            if (userCount == 0)
            {
                StoreUser("admin", "admin123", "Адміністратор", "адміністратор");
            }
        }

        static bool Register()
        {
            if (userCount == UserCapacity)
            {
                Console.WriteLine("Більше користувачів додати не можна.");
                return false;
            }

            string login = ReadText("Логін (3–20 символів): ", 3, 20);
            for (int i = 0; i < userCount; i++)
            {
                if (logins[i].ToLower() == login.ToLower())
                {
                    Console.WriteLine("Такий логін уже зайнятий.");
                    return false;
                }
            }

            string password = ReadPassword("Пароль (від 4 символів): ");
            if (password.Length < 4)
            {
                Console.WriteLine("Пароль закороткий.");
                return false;
            }

            string fullName = ReadName("Прізвище та ім'я: ", 2, 40);
            StoreUser(login, password, fullName, "користувач"); // роль не питаємо
            Console.WriteLine($"Користувача {login} створено.");
            return true;
        }

        // Повертає індекс користувача або -1
        static int Login()
        {
            string login = ReadText("Логін: ", 1, 20);
            string password = ReadPassword("Пароль: ");
            int hash = PasswordHash(password);

            for (int i = 0; i < userCount; i++)
            {
                if (logins[i].ToLower() == login.ToLower() && hashes[i] == hash && userActive[i])
                {
                    Console.WriteLine("Вітаємо, " + fullNames[i] + "!");
                    return i;
                }
            }

            Console.WriteLine("Неправильний логін або пароль.");
            return -1;
        }

        static bool IsAdmin()
        {
            return currentUser >= 0 && roles[currentUser] == "адміністратор";
        }

        // Захист дії: відмовляє, якщо роль не та
        static bool RequireAdmin()
        {
            if (IsAdmin())
            {
                return true;
            }
            Console.WriteLine("Відмовлено: дія доступна лише адміністратору.");
            return false;
        }
        static void ChangePassword()
        {
            if (currentUser < 0)
            {
                Console.WriteLine("Спершу увійдіть.");
                return;
            }

            string oldPassword = ReadPassword("Поточний пароль: ");
            if (PasswordHash(oldPassword) != hashes[currentUser])
            {
                Console.WriteLine("Неправильний поточний пароль.");
                return;
            }

            string first = ReadPassword("Новий пароль (від 4 символів): ");
            if (first.Length < 4)
            {
                Console.WriteLine("Пароль закороткий.");
                return;
            }

            string second = ReadPassword("Повторіть новий пароль: ");
            if (first != second)
            {
                Console.WriteLine("Паролі не збіглися.");
                return;
            }

            hashes[currentUser] = PasswordHash(first);
            Console.WriteLine("Пароль змінено.");
        }


        // Дослід: символ, його код і кількість байтів у UTF-8
        static void ShowCodes()
        {
            if (!RequireAdmin()) return;

            Console.Write("Введіть рядок: ");
            string text = Console.ReadLine() ?? "";

            Console.WriteLine($"{"Символ",-10}{"Код",10}{"Байтів",8}");
            for (int i = 0; i < text.Length; i++)
            {
                int length = 1;
                int code = (int)text[i];
                if (char.IsSurrogatePair(text, i)) // емодзі займає два char
                {
                    length = 2;
                    code = char.ConvertToUtf32(text, i);
                }

                string symbol = text.Substring(i, length);
                string shown = symbol == " " ? "пробіл" : symbol;
                Console.WriteLine($"{shown,-10}{code,10}{Encoding.UTF8.GetByteCount(symbol),8}");
                i += length - 1;
            }

            Console.WriteLine($"Разом char (Length): {text.Length}");
            Console.WriteLine($"Разом байтів UTF-8: {Encoding.UTF8.GetByteCount(text)}");
        }
    }
}


