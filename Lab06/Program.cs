using System;
using System.Globalization;
using System.Text;

namespace CinemaApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            bool running = true;
            while (running)
            {
                ShowMenu();
                string choice = (Console.ReadLine() ?? "").Trim();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": ShowAbout(); Pause(); break;
                    case "2": RunPricingTabulation(); Pause(); break;
                    case "3": RunHallRevenueTable(); Pause(); break;
                    case "0": running = false; break;
                    default: Console.WriteLine("Немає такого пункту меню."); Pause(); break;
                }
            }

            Console.WriteLine("Роботу завершено.");
        }

        static void ShowMenu()
        {
            Console.WriteLine("=== Кінотеатр — головне меню ===");
            Console.WriteLine("1 — довідка про тему");
            Console.WriteLine("2 — таблиця вартості квитків (табулювання)");
            Console.WriteLine("3 — таблиця виторгу по залах і днях");
            Console.WriteLine("0 — вихід");
            Console.Write("Ваш вибір: ");
        }

        //пауза та очищення екрана перед наступним кроком меню
        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу, щоб повернутися в меню...");
            Console.ReadKey(true);
            Console.Clear();
        }

        //довідка
        static void ShowAbout()
        {
            Console.WriteLine("Тема проєкту: №2 — Кінотеатр");
            Console.WriteLine("Головна сутність: Сеанс");
            Console.WriteLine("Поля запису та їхні типи:");
            Console.WriteLine("  - код сеансу (int)");
            Console.WriteLine("  - назва фільму (string)");
            Console.WriteLine("  - зал (string)");
            Console.WriteLine("  - дата й час (DateTime)");
            Console.WriteLine("  - ціна квитка (decimal)");
            Console.WriteLine("  - продано місць (int)");
            Console.WriteLine("  - усього місць (int)");
            Console.WriteLine("Підсумкова величина: заповненість залів у відсотках і касовий збір за день.");
        }

        //чистий метод обчислення        
        static double CalculateOrderAmount(double ticketPrice, double quantity)
        {
            double discountFactor = 1.0 - 0.03 * Math.Max(0.0, quantity - 1.0);
            if (discountFactor < 0.70)
            {
                discountFactor = 0.70;
            }
            return ticketPrice * quantity * discountFactor;
        }

        //метод табулювання з трьома параметрами 
        static void TabulateTicketCost(double from, double to, double step)
        {
            const double baseTicketPrice = 150.0;

            Console.WriteLine($"{"К-сть/Коеф.",14} | {"Сума (грн)",12}");
            Console.WriteLine("---------------+-------------");

            for (double x = from; x <= to + 1e-9; x += step)
            {
                double amount = CalculateOrderAmount(baseTicketPrice, x);
                Console.WriteLine($"{x,14:F2} | {amount,12:F2}");
            }
        }

        //підготовка параметрів і запуск табулювання
        static void RunPricingTabulation()
        {
            double from = ReadDouble("Введіть початок проміжку (0.5..10): ", 0.5, 10.0);
            double to = ReadDouble("Введіть кінець проміжку (0.5..20): ", from, 20.0);
            double step = ReadDouble("Введіть крок таблиці (0.1..5): ", 0.1, 5.0);

            Console.WriteLine();
            TabulateTicketCost(from, to, step);
        }

        //обчислення значення комірки виторгу для залу r та дня c
        static int CalculateCellRevenue(int row, int col)
        {
            return row * 100 + col * 50;
        }

        //побудова таблиці на два входи
        static void RunHallRevenueTable()
        {
            int rows = ReadInt("Введіть кількість рядків/залів (1..20): ", 1, 20);
            int cols = ReadInt("Введіть кількість стовпців/днів (1..14): ", 1, 14);

            int[] colSums = new int[cols];
            int grandTotal = 0;

            Console.WriteLine();
            Console.Write($"{"Зал/Рядок",-12}");
            for (int c = 1; c <= cols; c++)
            {
                Console.Write($"{$"День {c}",10}");
            }
            Console.WriteLine($"{"Разом",12}");

            for (int r = 1; r <= rows; r++)
            {
                int rowSum = 0;
                Console.Write($"{"Зал " + r,-12}");

                for (int c = 1; c <= cols; c++)
                {
                    int cellValue = CalculateCellRevenue(r, c);
                    rowSum += cellValue;
                    colSums[c - 1] += cellValue;
                    Console.Write($"{cellValue,10}");
                }

                grandTotal += rowSum;
                Console.WriteLine($"{rowSum,12}");
            }

            Console.Write($"{"Разом",-12}");
            for (int c = 0; c < cols; c++)
            {
                Console.Write($"{colSums[c],10}");
            }
            Console.WriteLine($"{grandTotal,12}");
        }

        //безпечне зчитування цілого числа
        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string raw = (Console.ReadLine() ?? "").Trim();

                if (!int.TryParse(raw, out int value))
                {
                    Console.WriteLine("Помилка: потрібно ввести ціле число.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути в межах від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }

        //безпечне зчитування дробового числа
        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string raw = (Console.ReadLine() ?? "").Trim().Replace(',', '.');

                if (!double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) ||
                    double.IsNaN(value) || double.IsInfinity(value))
                {
                    Console.WriteLine("Помилка: потрібно ввести коректне число.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути в межах від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }
    }
}
