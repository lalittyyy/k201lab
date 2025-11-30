using System;
using System.IO;
using System.Linq;

public class Program
{
    public static void Main()
    {
        bool sharik = true;
        while (sharik)
        {
            Console.Clear();
            Console.WriteLine("1. Завдання"); // C:\Users\succubs\Desktop\oiiii.txt
            Console.WriteLine("2. Вихiд");
            Console.Write("Оберiть дiю: ");
            string bobik = Console.ReadLine();

            if (bobik == "1")
            {
                Console.Clear();
                Console.Write("Введiть шлях до файлу (.txt): ");
                string rex = Console.ReadLine(); // шлях до файлу

                if (!File.Exists(rex)) // перевіряємо, чи існує файл
                {
                    Console.WriteLine("Файл не знайдено! Створiть файл i повторiть спробу.");
                    Console.ReadKey();
                    continue;
                }

                string barbos = File.ReadAllText(rex);

                if (string.IsNullOrWhiteSpace(barbos))
                {
                    Console.WriteLine("Файл порожнiй!");
                    Console.ReadKey();
                    continue;
                }

                if (barbos.Length == 8 && barbos.Contains('о') && barbos.Contains('м'))
                {
                    string bublik = "алгоритм";
                    File.WriteAllText(rex, bublik); // змінюємо сам файл
                    Console.WriteLine("Файл успiшно змiнений!");
                }
                else
                {
                    Console.WriteLine("Помилка: слово у файлi некоректне.");
                }

                Console.WriteLine("\nНатиснiть будь-яку клавiшу, щоб продовжити.");
                Console.ReadKey();
            }
            else if (bobik == "2")
            {
                sharik = false;
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Неправильний вибiр! Спробуйте ще раз.");
                Console.ReadKey();
            }
        }
    }
}
