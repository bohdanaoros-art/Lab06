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

            const int capacity = 100;
            double[] sessionAmounts = new double[capacity]; //масив сум/цін сеансів
            int count = 0;                                  //лічильник заповнених елементів

            bool running = true;
            while (running)
            {
                ShowMenu();
                string choice = (Console.ReadLine() ?? "").Trim();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAbout();
                        Pause();
                        break;

                    case "2":
                        double newAmount = ReadDoubleInRange("Введіть суму/ціну сеансу (0.01..100000): ", 0.01, 100000.0);
                        AddValue(sessionAmounts, ref count, newAmount, capacity);
                        Console.WriteLine($"Поточна кількість записів у Main: {count}");
                        Pause();
                        break;

                    case "3":
                        PrintValuesTable(sessionAmounts, count);
                        Pause();
                        break;

                    case "4":
                        if (count == 0)
                        {
                            Console.WriteLine("Масив порожній — статистики немає.");
                        }
                        else
                        {
                            FindMaxValue(sessionAmounts, count, out double maxVal, out int maxIndex);
                            CalculateSumAndAverage(sessionAmounts, count, out double sum, out double avg);
                            Console.WriteLine($"Кількість записів: {count}");
                            Console.WriteLine($"Загальна сума: {sum:F2} грн");
                            Console.WriteLine($"Середнє значення: {avg:F2} грн");
                            Console.WriteLine($"Найбільше значення: {maxVal:F2} грн (позиція/номер {maxIndex})");
                        }
                        Pause();
                        break;

                    case "5":
                        if (count == 0)
                        {
                            Console.WriteLine("Масив порожній — видаляти нічого.");
                        }
                        else
                        {
                            PrintValuesTable(sessionAmounts, count);
                            int removeIndex = ReadIntInRange($"Введіть індекс для видалення (0..{count - 1}): ", 0, count - 1);
                            RemoveAt(sessionAmounts, ref count, removeIndex);
                            Console.WriteLine("Після видалення:");
                            PrintValuesTable(sessionAmounts, count);
                        }
                        Pause();
                        break;

                    case "6":
                        RunValueVsReferenceDemo();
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
            Console.WriteLine("=== Кінотеатр — меню (ЛР №9) ===");
            Console.WriteLine("1 — довідка про тему");
            Console.WriteLine("2 — додати значення (суму/ціну сеансу)");
            Console.WriteLine("3 — показати таблицю значень");
            Console.WriteLine("4 — показати статистику (максимум, сума, середнє)");
            Console.WriteLine("5 — видалити елемент за індексом");
            Console.WriteLine("6 — дослід: значимий тип vs масив (посилання)");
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

        //довідка
        static void ShowAbout()
        {
            Console.WriteLine("Тема проєкту: №2 — Кінотеатр");
            Console.WriteLine("Головна сутність: Сеанс");
            Console.WriteLine("Поля запису: код сеансу (int), назва фільму (string), зал (string), дата й час (DateTime), ціна квитка (decimal), продано місць (int), усього місць (int).");
            Console.WriteLine("Підсумкова величина: заповненість залів у відсотках і касовий збір за день.");
        }

        //додавання значення в масив
        static void AddValue(double[] values, ref int count, double newValue, int capacity)
        {
            if (count >= capacity)
            {
                Console.WriteLine("Помилка: масив заповнений, нові елементи додати неможливо.");
                return;
            }

            values[count] = newValue;
            count++; // змінює змінну count у Main завдяки ref
        }

        //виведення вмісту масиву
        static void PrintValuesTable(double[] values, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Список порожній.");
                return;
            }

            Console.WriteLine($"{"Індекс",8} | {"Значення (грн)",16}");
            Console.WriteLine("---------+-----------------");
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{i,8} | {values[i],16:F2}");
            }
        }

        //пошук найбільшого значення та його індексу
        static void FindMaxValue(double[] values, int count, out double maxValue, out int maxIndex)
        {
            maxValue = values[0];
            maxIndex = 0;

            for (int i = 1; i < count; i++)
            {
                if (values[i] > maxValue)
                {
                    maxValue = values[i];
                    maxIndex = i;
                }
            }
        }

        //обчислення суми та середнього значення
        static void CalculateSumAndAverage(double[] values, int count, out double sum, out double average)
        {
            sum = 0.0;
            for (int i = 0; i < count; i++)
            {
                sum += values[i];
            }
            average = count > 0 ? sum / count : 0.0;
        }

        //видалення елемента з позиції
        static void RemoveAt(double[] values, ref int count, int index)
        {
            if (index < 0 || index >= count)
            {
                Console.WriteLine("Помилка: некоректний індекс елемента.");
                return;
            }

            for (int i = index; i < count - 1; i++)
            {
                values[i] = values[i + 1];
            }

            count--;
            values[count] = 0.0; // очищаємо звільнену комірку
        }

        //демонстрація різниці
        static void RunValueVsReferenceDemo()
        {
            int number = 100;
            int[] samplePrices = { 150, 200, 250 };

            Console.WriteLine($"До викликів: number = {number}, samplePrices[0] = {samplePrices[0]}");

            TryChangeInt(number);
            ChangeFirstArrayElement(samplePrices);

            Console.WriteLine($"Після викликів: number = {number}, samplePrices[0] = {samplePrices[0]}");
            Console.WriteLine("Пояснення: int передався копією (100 не змінилося), а масив — посиланням (елемент змінився на 999).");
        }

        static void TryChangeInt(int x)
        {
            x = 999; //змінюється лише локальна копія параметра
        }

        static void ChangeFirstArrayElement(int[] arr)
        {
            if (arr.Length > 0)
            {
                arr[0] = 999; //змінюється елемент у спільному масиві
            }
        }

        //зчитування дробового числа
        static double ReadDoubleInRange(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string raw = (Console.ReadLine() ?? "").Trim().Replace(',', '.');

                if (!double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) ||
                    double.IsNaN(value) || double.IsInfinity(value))
                {
                    Console.WriteLine("Помилка: введіть коректне число.");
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

        //зчитування цілого числа
        static int ReadIntInRange(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string raw = (Console.ReadLine() ?? "").Trim();

                if (!int.TryParse(raw, out int value))
                {
                    Console.WriteLine("Помилка: введіть ціле число.");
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
