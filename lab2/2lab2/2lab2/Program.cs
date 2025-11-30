using System;

class Program
{
    static void Main()
    {
        double andrii = -Math.PI / 2; //початок
        double denis = 3 * Math.PI / 2; //кінець
        double bogdan = Math.PI / 3; //крок
        double sasha, y; //аргумент і результат
        int vibor;

        while (true)
        {
            Console.WriteLine("Меню:");
            Console.WriteLine("1. Цикл з передумовою (while)");
            Console.WriteLine("2. Цикл з пiсляумовою (do...while)");
            Console.WriteLine("3. Вихід");
            Console.Write("Вибір: ");

            if (!int.TryParse(Console.ReadLine(), out vibor))
            {
                Console.WriteLine("Помилка вводу\n");
                continue;
            }

            if (vibor == 3) break;

            Console.Clear(); //очищення екрана перед обчисленням

            Console.WriteLine("\n x\t\t y");
            Console.WriteLine("------------------------");

            if (vibor == 1)
            {
                //цикл з передумовою
                sasha = andrii;
                while (sasha <= denis)
                {
                    try
                    {
                        y = Math.Pow(Math.Cos(sasha), 2) + 3 * Math.Sin(sasha);
                        if (double.IsNaN(y) || double.IsInfinity(y))
                            throw new Exception("невизначений результат");

                        Console.WriteLine($"{sasha:F4}\t {y:F4}");
                    }
                    catch (Exception pomylka)
                    {
                        Console.WriteLine($"{sasha:F4}\t {pomylka.Message}");
                    }

                    sasha += bogdan;
                }
            }
            else if (vibor == 2)
            {
                //цикл з післяумовою
                sasha = andrii;
                do
                {
                    try
                    {
                        y = Math.Pow(Math.Cos(sasha), 2) + 3 * Math.Sin(sasha);
                        if (double.IsNaN(y) || double.IsInfinity(y))
                            throw new Exception("невизначений результат");

                        Console.WriteLine($"{sasha:F4}\t {y:F4}");
                    }
                    catch (Exception pomylka)
                    {
                        Console.WriteLine($"{sasha:F4}\t {pomylka.Message}");
                    }

                    sasha += bogdan;
                } while (sasha <= denis);
            }
            else
            {
                Console.WriteLine("Невiрний вибiр\n");
            }

            Console.WriteLine("\nНатисни будь-яку клавiшу для продовження");
            Console.ReadKey(); //пауза перед поверненням у меню
            Console.Clear();   //очищення після виконання
        }
    }
}