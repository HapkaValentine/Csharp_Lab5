using Lab5;
using System;
using System.Collections.Generic;

namespace Lab5
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            MuseumManager manager = new MuseumManager();
            string filePath = "LR5-var3.xlsx";

            while (true)
            {
                Console.WriteLine("\n=== БАЗА ДАННЫХ МУЗЕЯ ===");
                Console.WriteLine("1. Чтение базы данных из Excel");
                Console.WriteLine("2. Просмотр базы данных");
                Console.WriteLine("3. Удаление элементов (по ключу)");
                Console.WriteLine("4. Добавление элементов");
                Console.WriteLine("5. Выполнение запросов (LINQ)");
                Console.WriteLine("6. Сохранение изменений в Excel");
                Console.WriteLine("0. Выход");
                Console.Write("Выбор: ");

                string choice = Console.ReadLine();
                try
                {
                    switch (choice)
                    {
                        case "1": manager.LoadData(filePath); Console.WriteLine("Данные успешно загружены."); break;
                        case "2": ViewData(manager); break;
                        case "3": DeleteMenu(manager); break;
                        case "4": AddMenu(manager); break;
                        case "5": QueryMenu(manager); break;
                        case "6": manager.SaveData(filePath); Console.WriteLine("Данные сохранены."); break;
                        case "0": return;
                        default: Console.WriteLine("Неверный ввод!"); break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
        }

        static void ViewData(MuseumManager manager)
        {
            Console.WriteLine("\n--- ЭКСПОНАТЫ ---");
            foreach (Exhibit e in manager.Exhibits) Console.WriteLine(e);
            Console.WriteLine("\n--- ПОСЕТИТЕЛИ ---");
            foreach (Visitor v in manager.Visitors) Console.WriteLine(v);
            Console.WriteLine("\n--- БИЛЕТЫ ---");
            foreach (Ticket t in manager.Tickets) Console.WriteLine(t);
        }

        static void DeleteMenu(MuseumManager manager)
        {
            Console.WriteLine("1. Удалить экспонат\n2. Удалить посетителя\n3. Удалить билет");
            int table = ReadInt("Выберите таблицу: ", 1, 3);
            int id = ReadInt("Введите ID для удаления: ", int.MinValue, int.MaxValue);

            bool result = false;
            if (table == 1) result = manager.DeleteExhibit(id);
            else if (table == 2) result = manager.DeleteVisitor(id);
            else if (table == 3) result = manager.DeleteTicket(id);

            Console.WriteLine(result ? "Удалено успешно." : "Элемент с таким ID не найден.");
        }

        static void AddMenu(MuseumManager manager)
        {
            Console.WriteLine("1. Добавить экспонат\n2. Добавить посетителя\n3. Добавить билет");
            int table = ReadInt("Выберите таблицу: ", 1, 3);

            if (table == 1)
            {
                int id = ReadInt("ID: ", 1, int.MaxValue);
                Console.Write("Название: "); string name = Console.ReadLine();
                Console.Write("Эпоха: "); string epoch = Console.ReadLine();
                manager.Exhibits.Add(new Exhibit(id, name, epoch));
            }
            else if (table == 2)
            {
                int id = ReadInt("ID: ", 1, int.MaxValue);
                Console.Write("ФИО: "); string name = Console.ReadLine();
                Console.Write("Город: "); string city = Console.ReadLine();
                manager.Visitors.Add(new Visitor(id, name, city));
            }
            else
            {
                int id = ReadInt("ID: ", 1, int.MaxValue);
                int exId = ReadInt("ID Экспоната: ", 1, int.MaxValue);
                int visId = ReadInt("ID Посетителя: ", 1, int.MaxValue);
                Console.Write("Дата (дд.мм.гггг): "); DateTime date = DateTime.Parse(Console.ReadLine());
                Console.Write("Цена: "); decimal price = decimal.Parse(Console.ReadLine());
                manager.Tickets.Add(new Ticket(id, exId, visId, date, price));
            }
            Console.WriteLine("Добавлено успешно.");
        }

        static void QueryMenu(MuseumManager manager)
        {
            Console.WriteLine("1. [1 табл] Общая сумма всех проданных билетов");
            Console.WriteLine("2. [2 табл] Какие экспонаты посещал посетитель с указанным ФИО");
            Console.WriteLine("3. [3 табл] ФИО посетителей, купивших билеты на экспонаты указанной эпохи");
            Console.WriteLine("4. [3 табл] Выручка от экспонатов Ренессанс за июнь 2023 (Пример из задания)");
            int choice = ReadInt("Выбор запроса: ", 1, 4);

            switch (choice)
            {
                case 1:
                    Console.WriteLine($"Сумма: {manager.Query1_TotalRevenue()} руб.");
                    break;
                case 2:
                    Console.Write("Введите ФИО посетителя: ");
                    string name = Console.ReadLine();
                    List<string> q2 = manager.Query2_ExhibitsByVisitor(name);
                    if (q2.Count == 0) Console.WriteLine("Ничего не найдено.");
                    foreach (string item in q2) Console.WriteLine(item);
                    break;
                case 3:
                    Console.Write("Введите эпоху (например, Ренессанс): ");
                    string epoch = Console.ReadLine();
                    List<string> q3 = manager.Query3_VisitorsByEpoch(epoch);
                    if (q3.Count == 0) Console.WriteLine("Ничего не найдено.");
                    foreach (string item in q3) Console.WriteLine(item);
                    break;
                case 4:
                    Console.WriteLine($"Суммарная выручка: {manager.Query4_RenaissanceRevenueJune2023()} руб.");
                    break;
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            int result;
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out result) && result >= min && result <= max)
                    return result;
                Console.WriteLine("Ошибка ввода! Попробуйте снова.");
            }
        }
    }
}