using System;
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
                Console.WriteLine("=== Кінотеатр — головне меню ===");
                Console.WriteLine("1 — довідка про тему");
                Console.WriteLine("2 — таблиця розрахунку вартості (табулювання)");
                Console.WriteLine("3 — таблиця виторгу по залах і днях");
                Console.WriteLine("0 — вихід");
                Console.Write("Ваш вибір: ");

                string choice = (Console.ReadLine() ?? "").Trim();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAbout();
                        Pause();
                        break;
                    case "2":
                        ShowPricingTable();
                        Pause();
                        break;
                    case "3":
                        ShowHallRevenueTable();
                        Pause();
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("Роботу завершено. До зустрічі!");
                        break;
                    default:
                        Console.WriteLine("Немає такого пункту меню. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
        }

        //пауза та очищення екрана перед наступним показом меню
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

        //табулювання функції з дробовим кроком
        static void ShowPricingTable()
        {
            const double baseTicketPrice = 150.0;
            double from = 1.0;
            double to = 4.5;
            double step = 0.5;

            Console.WriteLine("Таблиця вартості замовлення (базовий квиток 150,00 грн, крок 0.5):");
            Console.WriteLine($"{"Коеф./К-сть",14} | {"Сума (грн)",12}");
            Console.WriteLine("---------------+-------------");

            for (double x = from; x <= to + 1e-9; x += step)
            {
                //невелика знижка за більший обсяг
                double total = baseTicketPrice * x * (1.0 - 0.03 * (x - 1.0));
                Console.WriteLine($"{x,14:F2} | {total,12:F2}");
            }
        }

        //таблиця вкладеними циклами з динамічними розмірами та рядком підсумків
        static void ShowHallRevenueTable()
        {
            Console.Write("Введіть кількість рядків (залів, більше 0): ");
            if (!int.TryParse(Console.ReadLine(), out int rows) || rows <= 0)
            {
                Console.WriteLine("Помилка: кількість рядків має бути цілим числом більшим за 0.");
                return;
            }

            Console.Write("Введіть кількість стовпців (днів/слотів, більше 0): ");
            if (!int.TryParse(Console.ReadLine(), out int cols) || cols <= 0)
            {
                Console.WriteLine("Помилка: кількість стовпців має бути цілим числом більшим за 0.");
                return;
            }

            //масив для підсумків по кожному стовпцю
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
                int rowSum = 0; //лічильник суми рядка
                Console.Write($"{"Зал " + r,-12}");

                for (int c = 1; c <= cols; c++)
                {
                    //демонстраційне значення виторгу
                    int value = r * 100 + c * 50;
                    rowSum += value;
                    colSums[c - 1] += value;
                    Console.Write($"{value,10}");
                }

                grandTotal += rowSum;
                Console.WriteLine($"{rowSum,12}");
            }

            //рядок підсумків по стовпцях і загальний підсумок у правому нижньому куті
            Console.Write($"{"Разом",-12}");
            for (int c = 0; c < cols; c++)
            {
                Console.Write($"{colSums[c],10}");
            }
            Console.WriteLine($"{grandTotal,12}");
        }
    }
}
