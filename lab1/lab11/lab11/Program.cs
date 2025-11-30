using System;

namespace o
{
    public class Program
    {
        public static (int dogFirst, int dogLast) GetFirstAndLastDigit(int bobik)
        {
            int dogFirst = bobik / 100;
            int dogLast = bobik % 10;
            return (dogFirst, dogLast);
        }

        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Дано трьохзначне число. Вивести першу та останню цифру числа.");
                Console.WriteLine("1. Почати");
                Console.WriteLine("2. Вихiд");
                Console.Write("\nОберiть дiю: ");

                string rex = Console.ReadLine();

                if (rex == "2")
                {
                    Console.Clear();
                    Console.WriteLine("Бобiк каже: До зустрiчi! Натиснiть будь-яку клавiшу для виходу.");
                    Console.ReadKey();
                    break;
                }
                else if (rex == "1")
                {
                    Console.Clear();
                    Console.Write("Введiть трьохзначне число: ");
                    string sharik = Console.ReadLine();

                    if (int.TryParse(sharik, out int dog))
                    {
                        if ((dog >= 100 && dog <= 999) || (dog <= -100 && dog >= -999))
                        {
                            var (tuzik, barbos) = GetFirstAndLastDigit(Math.Abs(dog));
                            Console.WriteLine($"Перша цифра: {tuzik}, остання цифра: {barbos}");
                        }
                        else
                        {
                            Console.WriteLine("Помилка: введiть саме трьохзначне число!");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Помилка: введено не число!");
                    }

                    Console.WriteLine("\nНатиснiть будь-яку клавiшу, щоб повернутися в меню.");
                    Console.ReadKey();
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("Невiрний вибiр, собаче! Спробуй ще раз!");
                    Console.WriteLine("Натиснiть будь-яку клавiшу.");
                    Console.ReadKey();
                }
            }
        }
    }
}