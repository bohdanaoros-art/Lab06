using System;
using System.Globalization;
using System.Text;

namespace CinemaApp
{
    internal class Program
    {
        const int Capacity = 100;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            //сім паралельних масивів
            int[] ids = new int[Capacity];
            string[] movieTitles = new string[Capacity];
            string[] halls = new string[Capacity];
            DateTime[] sessionDates = new DateTime[Capacity];
            decimal[] ticketPrices = new decimal[Capacity];
            int[] soldSeats = new int[Capacity];
            int[] totalSeats = new int[Capacity];

            int count = 0;
            int nextId = 1;

            bool running = true;
            while (running)
            {
                ShowMenu();
                string choice = (Console.ReadLine() ?? "").Trim();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowSessionsTable(ids, movieTitles, halls, sessionDates, ticketPrices, soldSeats, totalSeats, count);
                        Pause();
                        break;

                    case "2":
                        AddSession(ids, movieTitles, halls, sessionDates, ticketPrices, soldSeats, totalSeats, ref count, ref nextId, Capacity);
                        Pause();
                        break;

                    case "3":
                        SeedSessions(ids, movieTitles, halls, sessionDates, ticketPrices, soldSeats, totalSeats, ref count, ref nextId, Capacity);
                        Pause();
                        break;

                    case "4":
                        ShowAbout();
                        Pause();
                        break;

                    case "0":
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Немає такого пункту меню.");
                        Pause();
                        break;
                }
            }

            Console.WriteLine("Роботу завершено.");
        }

        //головне меню
        static void ShowMenu()
        {
            Console.WriteLine("=== Кінотеатр — облік сеансів (ЛР №10) ===");
            Console.WriteLine("1 — показати всі сеанси");
            Console.WriteLine("2 — додати сеанс");
            Console.WriteLine("3 — заповнити демонстраційними даними (6 сеансів)");
            Console.WriteLine("4 — довідка про тему");
            Console.WriteLine("0 — вихід");
            Console.Write("Ваш вибір: ");
        }

        //пауза та очищення екрана
        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу, щоб повернутися в меню...");
            Console.ReadKey(true);
            Console.Clear();
        }

        //довідка про тему
        static void ShowAbout()
        {
            Console.WriteLine("Тема №2: Кінотеатр | Сутність: Сеанс");
            Console.WriteLine("Поля: код сеансу (int), назва фільму (string), зал (string), дата й час (DateTime), ціна квитка (decimal), продано місць (int), усього місць (int).");
            Console.WriteLine("Підсумкова величина: заповненість залів у відсотках і касовий збір.");
        }

        //заповнення готовими записами
        static void SeedSessions(
            int[] ids, string[] movieTitles, string[] halls, DateTime[] sessionDates,
            decimal[] ticketPrices, int[] soldSeats, int[] totalSeats,
            ref int count, ref int nextId, int capacity)
        {
            string[] demoTitles = { "Інтерстеллар", "Дюна: Частина друга", "Мавка", "Оппенгеймер", "Аватар: Шлях води", "Початок" };
            string[] demoHalls = { "Зал 1", "IMAX", "Зал 2", "Зал 1", "4DX", "Зал 3" };
            DateTime[] demoDates =
            {
                new DateTime(2026, 12, 11, 16, 00),
                new DateTime(2026, 12, 11, 19, 30),
                new DateTime(2026, 12, 11, 13, 15),
                new DateTime(2026, 12, 12, 18, 00),
                new DateTime(2026, 12, 12, 20, 45),
                new DateTime(2026, 12, 12, 15, 30)
            };
            decimal[] demoPrices = { 180.00m, 250.00m, 140.00m, 200.00m, 260.00m, 170.00m };
            int[] demoSold = { 80, 135, 65, 90, 50, 72 };
            int[] demoTotal = { 100, 150, 80, 100, 64, 90 };

            int added = 0;
            for (int i = 0; i < demoTitles.Length; i++)
            {
                if (count >= capacity)
                {
                    Console.WriteLine("Сховище заповнене — додано лише частину записів.");
                    break;
                }

                ids[count] = nextId;
                movieTitles[count] = demoTitles[i];
                halls[count] = demoHalls[i];
                sessionDates[count] = demoDates[i];
                ticketPrices[count] = demoPrices[i];
                soldSeats[count] = demoSold[i];
                totalSeats[count] = demoTotal[i];

                count++;
                nextId++;
                added++;
            }

            Console.WriteLine($"Додано демонстраційних сеансів: {added}. Усього в базі: {count}/{capacity}.");
        }

        //додавання нового сеансу
        static void AddSession(
            int[] ids, string[] movieTitles, string[] halls, DateTime[] sessionDates,
            decimal[] ticketPrices, int[] soldSeats, int[] totalSeats,
            ref int count, ref int nextId, int capacity)
        {
            if (count >= capacity)
            {
                Console.WriteLine($"Сховище заповнене (максимум {capacity} записів). Новий сеанс додати неможливо.");
                return;
            }

            string title = ReadNonEmptyText("Назва фільму: ");
            string hall = ReadNonEmptyText("Назва залу: ");
            DateTime dateTime = ReadDateTime("Дата і час (дд.мм.рррр гг:хх, наприклад 12.12.2026 18:30): ");
            decimal price = ReadDecimalInRange("Ціна квитка (грн, 1..10000): ", 1m, 10000m);
            int total = ReadIntInRange("Усього місць у залі (1..1000): ", 1, 1000);
            int sold = ReadIntInRange($"Продано місць (0..{total}): ", 0, total);

            ids[count] = nextId;
            movieTitles[count] = title;
            halls[count] = hall;
            sessionDates[count] = dateTime;
            ticketPrices[count] = price;
            soldSeats[count] = sold;
            totalSeats[count] = total;

            count++;
            nextId++;

            Console.WriteLine($"Додано сеанс №{ids[count - 1]} (позиція {count - 1}). Зайнято: {count}/{capacity}.");
        }

        //окремий метод підрахунку підсумкової величин
        static decimal CalculateTotalRevenueAndOccupancy(
            decimal[] ticketPrices, int[] soldSeats, int[] totalSeats, int count, out double occupancyPercent)
        {
            if (count <= 0)
            {
                occupancyPercent = 0.0;
                return 0m;
            }

            decimal totalRevenue = 0m;
            int totalSold = 0;
            int totalCapacity = 0;

            for (int i = 0; i < count; i++)
            {
                totalRevenue += ticketPrices[i] * soldSeats[i];
                totalSold += soldSeats[i];
                totalCapacity += totalSeats[i];
            }

            occupancyPercent = totalCapacity > 0 ? (double)totalSold / totalCapacity * 100.0 : 0.0;
            return totalRevenue;
        }

        //виведення всіх записів таблицею з підсумком
        static void ShowSessionsTable(
            int[] ids, string[] movieTitles, string[] halls, DateTime[] sessionDates,
            decimal[] ticketPrices, int[] soldSeats, int[] totalSeats, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Сеансів у сховищі поки немає.");
                return;
            }

            Console.WriteLine($"{"№",4}{"Назва фільму",-22}{"Зал",-10}{"Дата й час",17}{"Ціна",10}{"Місця",12}{"Збір",12}");
            Console.WriteLine("----------------------------------------------------------------------------------");

            for (int i = 0; i < count; i++)
            {
                decimal rowRevenue = ticketPrices[i] * soldSeats[i];
                string seatsText = $"{soldSeats[i]}/{totalSeats[i]}";

                Console.WriteLine(
                    $"{ids[i],4}" +
                    $"{movieTitles[i],-22}" +
                    $"{halls[i],-10}" +
                    $"{sessionDates[i],17:dd.MM.yyyy HH:mm}" +
                    $"{ticketPrices[i],10:F2}" +
                    $"{seatsText,12}" +
                    $"{rowRevenue,12:F2}"
                );
            }

            decimal totalRevenue = CalculateTotalRevenueAndOccupancy(ticketPrices, soldSeats, totalSeats, count, out double occupancyPercent);
            Console.WriteLine("----------------------------------------------------------------------------------");
            Console.WriteLine($"Записів: {count}. Середня заповненість залів: {occupancyPercent:F1}%. Загальний касовий збір: {totalRevenue:F2} грн.");
        }

        //допоміжні методи перевірки вводу
        static string ReadNonEmptyText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = (Console.ReadLine() ?? "").Trim();
                if (text.Length > 0)
                {
                    return text;
                }
                Console.WriteLine("Помилка: поле не може бути порожнім.");
            }
        }

        static DateTime ReadDateTime(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim();
                if (DateTime.TryParseExact(input, "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt))
                {
                    return dt;
                }
                Console.WriteLine("Помилка: введіть дату й час у форматі дд.мм.рррр гг:хх (наприклад, 12.12.2026 18:30).");
            }
        }

        static decimal ReadDecimalInRange(string prompt, decimal min, decimal max)
        {
            while (true)
            {
                Console.Write(prompt);
                string raw = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
                if (decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value) &&
                    value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine($"Помилка: введіть число від {min} до {max}.");
            }
        }

        static int ReadIntInRange(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string raw = (Console.ReadLine() ?? "").Trim();
                if (int.TryParse(raw, out int value) && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine($"Помилка: введіть ціле число від {min} до {max}.");
            }
        }
    }
}
