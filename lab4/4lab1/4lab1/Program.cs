using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

class Student
{
    public string barbosPrizvishe;
    public DateTime tuzikDataNar;
    public string gavMisceNar;

    public Student(string barbos, string data, string gav)
    {
        if (!DateTime.TryParseExact(data, "dd:MM:yy", CultureInfo.InvariantCulture, DateTimeStyles.None, out tuzikDataNar))
        {
            throw new FormatException("Невiрний формат дати! Використовуйте ДД:ММ:РР");
        }

        barbosPrizvishe = barbos;
        gavMisceNar = gav;
    }
}

class Program
{
    static void Main()
    {
        List<Student> barbos = new List<Student>();

        barbos.Add(new Student("Пiнкман", "12:03:04", "Київ"));
        barbos.Add(new Student("Хайзмберг", "01:12:05", "Львiв"));
        barbos.Add(new Student("Кадзiма", "12:03:04", "Одеса"));
        barbos.Add(new Student("Кiсiмото", "25:06:03", "Харкiв"));
        barbos.Add(new Student("Цукiрберг", "19:09:03", "Полтава"));
        barbos.Add(new Student("Нюєл", "01:12:05", "Днiпро"));
        barbos.Add(new Student("Старк", "10:10:04", "Вiнниця"));
        barbos.Add(new Student("Узумакi", "14:02:04", "Тернопiль"));
        barbos.Add(new Student("Хетвiлд", "05:05:06", "Житомир"));
        barbos.Add(new Student("Серман", "12:03:04", "Чернiвцi"));

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Реєстр студентiв ===");
            Console.WriteLine("1. Показати всiх");
            Console.WriteLine("2. Показати двiйнят (однаковi день i мiсяць)");
            Console.WriteLine("3. Додати нового студента");
            Console.WriteLine("4. Вихiд");
            Console.Write("Вибiр: ");
            string tuzik = Console.ReadLine();

            if (tuzik == "1")
            {
                Console.Clear();
                var sorted = barbos.OrderBy(s => s.tuzikDataNar).ToList();
                PrintTable(sorted);
                Pause();
            }
            else if (tuzik == "2")
            {
                Console.Clear();
                var dvijny = barbos
                    .GroupBy(s => new { s.tuzikDataNar.Day, s.tuzikDataNar.Month })
                    .Where(g => g.Count() > 1);

                foreach (var grupa in dvijny)
                {
                    Console.WriteLine($"День: {grupa.Key.Day:00}, Мiсяць: {grupa.Key.Month:00}");
                    PrintTable(grupa.ToList());
                    Console.WriteLine();
                }

                Pause();
            }
            else if (tuzik == "3")
            {
                Console.Clear();
                try
                {
                    Console.Write("Прiзвище: ");
                    string barbosPriz = Console.ReadLine();

                    Console.Write("Дата (ДД:ММ:РР): ");
                    string barbosData = Console.ReadLine();

                    Console.Write("Мiсце народження: ");
                    string gavMisce = Console.ReadLine();

                    barbos.Add(new Student(barbosPriz, barbosData, gavMisce));
                    Console.WriteLine("Успiшно додано!");
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Помилка: {e.Message}");
                }
                Pause();
            }
            else if (tuzik == "4")
            {
                break;
            }
        }
    }

    static void PrintTable(List<Student> list)
    {
        Console.WriteLine("+----------------+-------------+-------------------+");
        Console.WriteLine("|   Прiзвище     |  Дата нар.  | Мiсце народження  |");
        Console.WriteLine("+----------------+-------------+-------------------+");
        foreach (var s in list)
        {
            Console.WriteLine($"| {s.barbosPrizvishe,-14} | {s.tuzikDataNar:dd:MM:yy}     | {s.gavMisceNar,-17} |");
        }
        Console.WriteLine("+----------------+-------------+-------------------+");
    }

    static void Pause()
    {
        Console.WriteLine("\nНатиснiть будь-що щоб продовжити.");
        Console.ReadKey();
    }
}
