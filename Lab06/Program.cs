using System;
using System.Globalization;
using System.Text;

namespace CinemaApp
{
    internal class Program
    {
        //місткість сховища записів
        const int Capacity = 100;

        //сім паралельних масивів
        static int[] ids = new int[Capacity];
        static string[] movieTitles = new string[Capacity];
        static string[] halls = new string[Capacity];
        static DateTime[] sessionDates = new DateTime[Capacity];
        static decimal[] ticketPrices = new decimal[Capacity];
        static int[] soldSeats = new int[Capacity];
        static int[] totalSeats = new int[Capacity];

        static int count = 0;  //кількість реально заповнених комірок
        static int nextId = 1; //лічильник для автонумерації

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            //три демонстраційні записи для швидкої перевірки
            Seed();

            bool running = true;
            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("=== Кінотеатр: облік сеансів ===");
                Console.WriteLine("1 — додати сеанс");
                Console.WriteLine("2 — показати всі сеанси");
                Console.WriteLine("3 — знайти сеанс за номером");
                Console.WriteLine("4 — видалити сеанс за номером");
                Console.WriteLine("0 — вихід");
                Console.Write("Ваш вибір: ");

                string choice = (Console.ReadLine() ?? "").Trim();

                switch (choice)
                {
                    case "1":
                        AddSession();
                        break;
                    case "2":
                        PrintAllSessions();
                        break;
                    case "3":
                        FindSessionById();
                        break;
                    case "4":
                        DeleteSessionById();
                        break;
                    case "0":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Немає такого пункту меню. Спробуйте ще раз.");
                        break;
                }
            }

            Console.WriteLine("Роботу завершено.");
        }

        //запис у першу вільну комірку всіх паралельних масивів
        static void Store(string title, string hall, DateTime dateTime, decimal price, int sold, int total)
        {
            ids[count] = nextId;
            movieTitles[count] = title;
            halls[count] = hall;
            sessionDates[count] = dateTime;
            ticketPrices[count] = price;
            soldSeats[count] = sold;
            totalSeats[count] = total;

            count++;
            nextId++;
        }

        //демонстраційні дані
        static void Seed()
        {
            Store("Інтерстеллар", "Зал 1",
                new DateTime(2026, 12, 10, 18, 30, 0), 180.00m, 85, 100);

            Store("Дюна: Частина друга", "IMAX",
                new DateTime(2026, 12, 10, 21, 0, 0), 240.00m, 120, 150);

            Store("Мавка", "Зал 2",
                new DateTime(2026, 12, 11, 14, 15, 0), 140.00m, 40, 80);
        }

        //допоміжний метод рівня Б: повертає індекс запису за номером або -1, якщо не знайдено
        static int IndexOfId(int id)
        {
            for (int i = 0; i < count; i++)
            {
                if (ids[i] == id)
                {
                    return i;
                }
            }
            return -1;
        }

        //додавання нового сеансу з перевіркою всіх полів
        static void AddSession()
        {
            if (count >= Capacity)
            {
                Console.WriteLine($"Сховище заповнене: максимум {Capacity} записів.");
                return;
            }

            Console.WriteLine("--- Новий сеанс ---");

            Console.Write("Назва фільму: ");
            string title = (Console.ReadLine() ?? "").Trim();
            if (title.Length == 0)
            {
                Console.WriteLine("Помилка: назва фільму не може бути порожньою.");
                return;
            }

            Console.Write("Зал: ");
            string hall = (Console.ReadLine() ?? "").Trim();
            if (hall.Length == 0)
            {
                Console.WriteLine("Помилка: назва залу не може бути порожньою.");
                return;
            }

            Console.Write("Дата і час сеансу (дд.мм.рррр гг:хх, наприклад 12.12.2026 19:00): ");
            string dateText = (Console.ReadLine() ?? "").Trim();
            bool dateOk = DateTime.TryParseExact(
                dateText,
                "dd.MM.yyyy HH:mm",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime dateTime
            );
            if (!dateOk)
            {
                Console.WriteLine("Помилка: некоректна дата або час. Потрібен формат дд.мм.рррр гг:хх.");
                return;
            }

            Console.Write("Ціна квитка, грн: ");
            string priceText = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
            bool priceOk = decimal.TryParse(
                priceText,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out decimal price
            );
            if (!priceOk || price <= 0)
            {
                Console.WriteLine("Помилка: ціна має бути додатним числом.");
                return;
            }

            Console.Write("Усього місць у залі: ");
            if (!int.TryParse(Console.ReadLine(), out int total) || total <= 0)
            {
                Console.WriteLine("Помилка: кількість місць має бути додатним цілим числом.");
                return;
            }

            Console.Write("Продано місць: ");
            if (!int.TryParse(Console.ReadLine(), out int sold) || sold < 0 || sold > total)
            {
                Console.WriteLine($"Помилка: продано місць має бути цілим числом від 0 до {total}.");
                return;
            }

            Store(title, hall, dateTime, price, sold, total);
            Console.WriteLine($"Додано сеанс №{ids[count - 1]} на позицію {count - 1}. Зайнято: {count}/{Capacity}.");
        }

        //виведення всіх сеансів у вигляді таблиці
        static void PrintAllSessions()
        {
            if (count == 0)
            {
                Console.WriteLine("Сеансів у списку немає.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine(" №  | Фільм                | Зал          | Дата й час       | Ціна       | Місця       | Збір");
            Console.WriteLine("----+----------------------+--------------+------------------+------------+-------------+------------");

            decimal totalRevenue = 0m;
            int totalSold = 0;
            int totalCapacity = 0;

            for (int i = 0; i < count; i++)
            {
                decimal revenue = soldSeats[i] * ticketPrices[i];
                double occupancy = totalSeats[i] > 0 ? (double)soldSeats[i] / totalSeats[i] * 100.0 : 0.0;
                string seatsInfo = $"{soldSeats[i]}/{totalSeats[i]} ({occupancy:F0}%)";

                Console.WriteLine(
                    $"{ids[i],3} | " +
                    $"{movieTitles[i],-20} | " +
                    $"{halls[i],-12} | " +
                    $"{sessionDates[i]:dd.MM.yyyy HH:mm} | " +
                    $"{ticketPrices[i],10:F2} | " +
                    $"{seatsInfo,-11} | " +
                    $"{revenue,10:F2}"
                );

                totalRevenue += revenue;
                totalSold += soldSeats[i];
                totalCapacity += totalSeats[i];
            }

            double overallOccupancy = totalCapacity > 0 ? (double)totalSold / totalCapacity * 100.0 : 0.0;

            Console.WriteLine("----+----------------------+--------------+------------------+------------+-------------+------------");
            Console.WriteLine(
                $"Усього сеансів: {count} | " +
                $"Загальна заповненість: {overallOccupancy:F1}% ({totalSold}/{totalCapacity}) | " +
                $"Касовий збір: {totalRevenue:F2} грн"
            );
        }

        //пошук сеансу за номером
        static void FindSessionById()
        {
            Console.Write("Введіть номер сеансу для пошуку: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Помилка: номер має бути цілим числом.");
                return;
            }

            int index = IndexOfId(id);
            if (index == -1)
            {
                Console.WriteLine($"Сеанс із номером {id} не знайдено.");
                return;
            }

            decimal revenue = soldSeats[index] * ticketPrices[index];
            double occupancy = (double)soldSeats[index] / totalSeats[index] * 100.0;

            Console.WriteLine($"Знайдено сеанс на позиції {index} (індекс масиву):");
            Console.WriteLine($"Номер: {ids[index]}");
            Console.WriteLine($"Фільм: {movieTitles[index]}");
            Console.WriteLine($"Зал: {halls[index]}");
            Console.WriteLine($"Дата й час: {sessionDates[index]:dd.MM.yyyy HH:mm}");
            Console.WriteLine($"Ціна квитка: {ticketPrices[index]:F2} грн");
            Console.WriteLine($"Місця: продано {soldSeats[index]} з {totalSeats[index]} ({occupancy:F1}%)");
            Console.WriteLine($"Збір за сеанс: {revenue:F2} грн");
        }

        static void DeleteSessionById()
        {
            Console.Write("Введіть номер сеансу для видалення: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Помилка: номер має бути цілим числом.");
                return;
            }

            int index = IndexOfId(id);
            if (index == -1)
            {
                Console.WriteLine($"Сеанс із номером {id} не знайдено.");
                return;
            }

            Console.WriteLine($"Видаляємо сеанс №{ids[index]} («{movieTitles[index]}», {halls[index]}).");

            //зсув усіх наступних елементів на одну позицію вліво
            for (int i = index; i < count - 1; i++)
            {
                ids[i] = ids[i + 1];
                movieTitles[i] = movieTitles[i + 1];
                halls[i] = halls[i + 1];
                sessionDates[i] = sessionDates[i + 1];
                ticketPrices[i] = ticketPrices[i + 1];
                soldSeats[i] = soldSeats[i + 1];
                totalSeats[i] = totalSeats[i + 1];
            }


            count--;
            ids[count] = 0;
            movieTitles[count] = "";
            halls[count] = "";
            sessionDates[count] = default;
            ticketPrices[count] = 0m;
            soldSeats[count] = 0;
            totalSeats[count] = 0;

            Console.WriteLine($"Сеанс видалено. Залишилось записів: {count}/{Capacity}.");
        }
    }
}