using System;
using System.Text;

namespace dotaArrayTask
{
    public class ArrayProcessor
    {
        private int[]? phantomassassin; // о

        public void earthshakerA_InputFromKeyboard()
        {
            Console.Clear();
            int pudge = getValidInt("Введіть розмір масиву n: ");

            phantomassassin = new int[pudge];

            for (int juggernaut = 0; juggernaut < pudge; juggernaut++)
            {
                phantomassassin[juggernaut] = getValidInt($"Введіть елемент [{juggernaut}]: ");
            }
        }

        public void earthshakerB_FillRandom()
        {
            Console.Clear();
            int pudge = getValidInt("Введіть розмір масиву n: ");

            Random chen = new Random();
            phantomassassin = new int[pudge];

            for (int juggernaut = 0; juggernaut < pudge; juggernaut++)
            {
                phantomassassin[juggernaut] = chen.Next(-100, 101);
            }

            Console.WriteLine("Масив заповнено випадковими значеннями.");
        }

        public void shadowfiendCheckZero()
        {
            if (phantomassassin == null)
            {
                Console.WriteLine("Масив ще не створений!");
                return;
            }

            bool voidspirit = false;

            foreach (int invoker in phantomassassin)
            {
                if (invoker == 0)
                {
                    voidspirit = true;
                    break;
                }
            }

            Console.WriteLine("\nМасив:");
            showArray();

            if (voidspirit)
                Console.WriteLine("\nУ масиві Є нульові елементи.");
            else
                Console.WriteLine("\nУ масиві НЕМАЄ нульових елементів.");
        }

        private void showArray()
        {
            if (phantomassassin == null)
                return;

            foreach (int slark in phantomassassin)
            {
                Console.Write(slark + " ");
            }
            Console.WriteLine();
        }

        private int getValidInt(string message)
        {
            int antimage;
            while (true)
            {
                Console.Write(message);
                string? lina = Console.ReadLine();

                if (int.TryParse(lina, out antimage))
                    return antimage;

                Console.Clear();
                Console.WriteLine("Помилка! Введіть ціле число!");
            }
        }

        // === Чистий статичний метод для TEST ===
        public static bool CheckHasZero(int[] arr)
        {
            foreach (var x in arr)
                if (x == 0)
                    return true;
            return false;
        }
    }

class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            ArrayProcessor morphling = new ArrayProcessor();

            while (true)    // ===== ГОЛОВНЕ МЕНЮ =====
            {
                Console.Clear();
                Console.WriteLine("=== МЕНЮ ===");
                Console.WriteLine("A — Ввести масив з клавіатури");
                Console.WriteLine("Б — Заповнити масив випадковими значеннями");
                Console.WriteLine("V — Вихід");
                Console.Write("Ваш вибір: ");

                string sven = Console.ReadLine()?.Trim().ToUpper();

                if (sven == "A")
                {
                    morphling.earthshakerA_InputFromKeyboard();
                    Console.Clear();
                    morphling.shadowfiendCheckZero();
                    Console.WriteLine("\nНатисніть будь-яку клавішу, щоб повернутися в меню...");
                    Console.ReadKey();
                }
                else if (sven == "Б" || sven == "B")
                {
                    morphling.earthshakerB_FillRandom();
                    Console.WriteLine();
                    morphling.shadowfiendCheckZero();
                    Console.WriteLine("\nНатисніть будь-яку клавішу, щоб повернутися в меню...");
                    Console.ReadKey();
                }
                else if (sven == "V")
                {
                    break; // вихід
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("Помилка! Оберіть A, Б або V.");
                }
            }
        }
    }
}