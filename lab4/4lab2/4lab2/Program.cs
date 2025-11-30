using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace RozkladPar
{
    class Para
    {
        private int sharik; // номер пари
        private string bobik; // день тижня
        private string tuzik; // предмет
        private string rex; // прiзвище викладача
        private string laika; // форма заняття

        public int Sharik
        {
            get { return sharik; }
            set
            {
                // перевірка діапазону 
                if (value < 1 || value > 10)
                    throw new Exception("Номер пари має бути вiд 1 до 10");
                sharik = value;
            }
        }

        public string Bobik
        {
            get { return bobik; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("День тижня не може бути порожнiм");
                bobik = value;
            }
        }

        public string Tuzik
        {
            get { return tuzik; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Назва предмету не може бути порожньою");
                tuzik = value;
            }
        }

        public string Rex
        {
            get { return rex; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Прiзвище викладача не може бути порожнiм");
                rex = value;
            }
        }

        public string Laika
        {
            get { return laika; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Форма заняття не може бути порожньою");
                laika = value;
            }
        }

        public Para() { }

        public Para(int sharik, string bobik, string tuzik, string rex, string laika)
        {
            Sharik = sharik;
            Bobik = bobik;
            Tuzik = tuzik;
            Rex = rex;
            Laika = laika;
        }

        public override string ToString()
        {
            return $"{Sharik};{Bobik};{Tuzik};{Rex};{Laika}";
        }

        public static Para FromString(string line)
        {
            var parts = line.Split(';');
            return new Para(
                int.Parse(parts[0]),
                parts[1],
                parts[2],
                parts[3],
                parts[4]
            );
        }
    }

    class Program
    {
        static string filePath = "rozklad.txt";
        static List<Para> list = new List<Para>();

        static void Main()
        {
            // ... (Ініціалізація даних залишається без змін)
            if (!File.Exists(filePath) || new FileInfo(filePath).Length == 0)
            {
                Console.WriteLine("Файл розкладу не знайдено — створюю новий з тестовими даними.");
                list = new List<Para>
                {
                    new Para(1, "Понедiлок", "Математика", "Iваненко", "Лекцiя"),
                    new Para(2, "Понедiлок", "Фiзика", "Петренко", "Практика"),
                    new Para(3, "Вiвторок", "Програмування", "Коваль", "Лабораторна"),
                    new Para(4, "Вiвторок", "Iсторiя", "Мельник", "Лекцiя"),
                    new Para(5, "Середа", "Бiологiя", "Гуменюк", "Семiнар"),
                    new Para(6, "Середа", "Англiйська", "Ковтун", "Практика"),
                    new Para(7, "Четвер", "Хiмiя", "Кравець", "Лекцiя"),
                    new Para(8, "П’ятниця", "Фiлософiя", "Шевченко", "Семiнар"),
                    new Para(9, "П’ятниця", "Iнформатика", "Романюк", "Лабораторна"),
                    new Para(10, "Субота", "Фiзкультура", "Сидоренко", "Практика")
                };
                Save();
                Console.WriteLine("Базу створено!\n");
            }
            else
            {
                list = File.ReadAllLines(filePath)
                           .Where(x => x.Length > 0)
                           .Select(Para.FromString)
                           .ToList();
            }

            ConsoleKeyInfo key;
            do
            {
                Console.Clear();
                Console.WriteLine("=== РОЗКЛАД ПАР ===");
                Console.WriteLine("a - додати");
                Console.WriteLine("r - редагувати");
                Console.WriteLine("d - видалити");
                Console.WriteLine("v - вивести");
                Console.WriteLine("s - сортувати за днем тижня");
                Console.WriteLine("p - пошук за прiзвищем викладача");
                Console.WriteLine("Enter - вихiд");
                Console.Write("\nВибiр: ");

                key = Console.ReadKey();
                Console.Clear();

                switch (key.Key)
                {
                    case ConsoleKey.A: Add(); break;
                    case ConsoleKey.R: Edit(); break;
                    case ConsoleKey.D: Delete(); break;
                    case ConsoleKey.V: Show(); break;
                    case ConsoleKey.S: Sort(); break;
                    case ConsoleKey.P: Search(); break;
                }

                Save();
                if (key.Key != ConsoleKey.Enter)
                {
                    Console.WriteLine("\nНатиснiть будь-яку клавiшу.");
                    Console.ReadKey();
                }
            }
            while (key.Key != ConsoleKey.Enter);
        }



        static void Add()
        {
            while (true)
            {
                try
                {
                    Console.Clear();
                    Console.WriteLine("=== ДОДАВАННЯ ПАРИ ===");

                    int sharik;
                    string bobik, tuzik, rex, laika;

                    while (true)
                    {
                        Console.Write("Номер пари (вiд 1 до 10): ");
                        string input = Console.ReadLine();

                        if (int.TryParse(input, out sharik))
                        {
                            if (sharik >= 1 && sharik <= 10)
                            {
                                break; 
                            }
                            else
                            {
                                Console.WriteLine("Помилка: Номер пари має бути вiд 1 до 10.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Помилка: Введене значення не є коректним числом.");
                        }
                    }


                    Console.Write("День тижня: ");
                    bobik = Console.ReadLine();
                    Console.Write("Предмет: ");
                    tuzik = Console.ReadLine();
                    Console.Write("Прiзвище викладача: ");
                    rex = Console.ReadLine();
                    Console.Write("Форма заняття: ");
                    laika = Console.ReadLine();

                    list.Add(new Para(sharik, bobik, tuzik, rex, laika));
                    Console.WriteLine("\nДодано!");
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nПомилка: {ex.Message}");
                    Console.WriteLine("Натиснiть будь-яку клавiшу для повтору.");
                    Console.ReadKey();
                }
            }
        }



        static void Edit()
        {
            while (true)
            {
                try
                {
                    Console.Clear();
                    Console.WriteLine("=== РЕДАГУВАННЯ ===");
                    Show();

                    int num;
                    Console.Write("\nВведiть номер пари для редагування: ");


                    if (!int.TryParse(Console.ReadLine(), out num))
                    {
                        throw new FormatException("Некоректний формат вводу. Введiть число.");
                    }

                    var para = list.FirstOrDefault(x => x.Sharik == num);
                    if (para == null) throw new Exception("Такої пари не знайдено");

                    Console.Write($"Новий день тижня (Поточний: {para.Bobik}): ");
                    string newBobik = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newBobik)) para.Bobik = newBobik;

                    Console.Write($"Новий предмет (Поточний: {para.Tuzik}): ");
                    string newTuzik = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newTuzik)) para.Tuzik = newTuzik;

                    Console.Write($"Нове прiзвище викладача (Поточний: {para.Rex}): ");
                    string newRex = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newRex)) para.Rex = newRex;

                    Console.Write($"Нова форма заняття (Поточна: {para.Laika}): ");
                    string newLaika = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newLaika)) para.Laika = newLaika;


                    Console.WriteLine("\nОновлено!");
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nПомилка: {ex.Message}");
                    Console.WriteLine("Натиснiть будь-яку клавiшу для повтору.");
                    Console.ReadKey();
                }
            }
        }



        static void Delete()
        {
            while (true)
            {
                try
                {
                    Console.Clear();
                    Console.WriteLine("=== ВИДАЛЕННЯ ===");
                    Show();

                    int num;
                    Console.Write("\nВведiть номер пари для видалення: ");

                    if (!int.TryParse(Console.ReadLine(), out num))
                    {
                        throw new FormatException("Некоректний формат вводу. Введiть число.");
                    }

                    var para = list.FirstOrDefault(x => x.Sharik == num);
                    if (para == null) throw new Exception("Не знайдено");

                    list.Remove(para);
                    Console.WriteLine("\nВидалено!");
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nПомилка: {ex.Message}");
                    Console.WriteLine("Натиснiть будь-яку клавiшу для повтору.");
                    Console.ReadKey();
                }
            }
        }



        static void Show()
        {
            Console.WriteLine("Номер | День тижня | Предмет | Викладач | Форма");
            Console.WriteLine(new string('-', 60));
            foreach (var p in list)
                Console.WriteLine($"{p.Sharik,5} | {p.Bobik,-12} | {p.Tuzik,-15} | {p.Rex,-12} | {p.Laika,-10}");
        }

        static void Sort()
        {
            list = list.OrderBy(x => x.Bobik).ToList();
            Console.WriteLine("Вiдсортовано за днем тижня (алфавітний порядок)!");
        }

        static void Search()
        {
            while (true)
            {
                try
                {
                    Console.Clear();
                    Console.WriteLine("=== ПОШУК ===");
                    Console.Write("Введiть прiзвище викладача: ");
                    string rex = Console.ReadLine();

                    var res = list.Where(x => x.Rex.ToLower().Contains(rex.ToLower())).ToList();

                    if (res.Count == 0)
                        Console.WriteLine("\nНiчого не знайдено.");
                    else
                    {
                        Console.WriteLine("\nРезультати пошуку:");
                        foreach (var p in res)
                            Console.WriteLine($"{p.Sharik}. {p.Bobik} - {p.Tuzik} ({p.Rex}, {p.Laika})");
                    }

                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nПомилка: {ex.Message}");
                    Console.WriteLine("Натиснiть будь-яку клавiшу для повтору.");
                    Console.ReadKey();
                }
            }
        }

        static void Save()
        {
            File.WriteAllLines(filePath, list.Select(x => x.ToString()));
        }
    }
}