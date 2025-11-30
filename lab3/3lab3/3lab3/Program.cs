using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        string bobik = ""; // шлях до вхidного файлу
        string sharik = ""; // текст з файлу
        string tuzik = ""; // iнвертований текст

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== МЕНЮ ===");
            Console.WriteLine("1. Вказати шлях до файлу");
            Console.WriteLine("2. Iнвертувати рядок i записати у новий файл");
            Console.WriteLine("3. Вихid");
            Console.Write("Введiть номер дii: ");
            string rex = Console.ReadLine();

            if (rex == "1")
            {
                Console.Clear();
                Console.Write("Введiть шлях до файлу (.txt): ");
                bobik = Console.ReadLine();

                if (File.Exists(bobik))
                {
                    Console.WriteLine("Файл знайдено!");
                }
                else
                {
                    Console.WriteLine("Файл не iснує! Спробуйте ще раз.");
                }
                Console.WriteLine("Натиснiть будь-яку клавiшу.");
                Console.ReadKey();
            }
            else if (rex == "2")
            {
                Console.Clear();

                if (!File.Exists(bobik))
                {
                    Console.WriteLine("Спочатку вкажiть коректний шлях до файлу!");
                }
                else
                {
                    sharik = File.ReadAllText(bobik, Encoding.UTF8);

                    // iнвертуємо
                    char[] barbos = sharik.ToCharArray();
                    Array.Reverse(barbos);
                    tuzik = new string(barbos);

                    // створення нового файлу
                    string folder = @"C:\Users\succubs\Desktop"; // ПОМІНЯТИ НА ІШОМУ ПРИСТРОЇ
                    string polkan = Path.Combine(folder, "result_" + DateTime.Now.ToString("HHmmss") + ".txt");
                    File.WriteAllText(polkan, tuzik, Encoding.UTF8);


                    Console.WriteLine($"Результат записано у файл: {polkan}");
                }

                Console.WriteLine("Натиснiть будь-яку клавiшу.");
                Console.ReadKey();
            }
            else if (rex == "3")
            {
                break; // вихid з циклу
            }
            else
            {
                Console.WriteLine("Невiрний вибiр. Натиснiть будь-яку клавiшу.");
                Console.ReadKey();
            }
        }
    }
}