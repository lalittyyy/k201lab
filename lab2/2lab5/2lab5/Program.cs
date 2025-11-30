using System;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== МЕНЮ ===");
            Console.WriteLine("1. Ввести матрицi з клавiатури");
            Console.WriteLine("2. Згенерувати матрицi випадково");
            Console.WriteLine("0. Вихiд");
            Console.Write("Ваш вибiр: ");

            string vibor = Console.ReadLine();

            switch (vibor)
            {
                case "1":
                    RunTask(false);
                    break;
                case "2":
                    RunTask(true);
                    break;
                case "0":
                    Console.WriteLine("Програму завершено.");
                    return;
                default:
                    Console.WriteLine("Некоректний вибiр, спробуйте ще раз.");
                    Console.ReadKey();
                    break;
            }
        }
    }

    static void RunTask(bool randomFill)
    {
        //введення розміру матриці з перевіркою
        int murzik; //розмірність n
        while (true)
        {
            Console.Write("Введiть розмiр матриць n: ");
            if (int.TryParse(Console.ReadLine(), out murzik) && murzik > 0)
                break;
            Console.WriteLine("Некоректне значення! Введiть додатне число.");
        }

        int[,] barsik = new int[murzik, murzik]; //матриця А
        int[,] sharik = new int[murzik, murzik]; //матриця B

        if (randomFill)
        {
            //заповнення випадковими числами
            Console.WriteLine("\nМатрицi будуть заповненi випадковими числами [-100;100]");
            Random tom = new Random();
            for (int i = 0; i < murzik; i++)
            {
                for (int j = 0; j < murzik; j++)
                {
                    barsik[i, j] = tom.Next(-100, 101);
                    sharik[i, j] = tom.Next(-100, 101);
                }
            }
        }
        else
        {
            //заповнення з клавіатури
            Console.WriteLine("\nВведiть елементи матрицi A:");
            for (int i = 0; i < murzik; i++)
            {
                for (int j = 0; j < murzik; j++)
                {
                    barsik[i, j] = ReadInt($"A[{i + 1},{j + 1}]: ");
                }
            }

            Console.WriteLine("\nВведiть елементи матрицi B:");
            for (int i = 0; i < murzik; i++)
            {
                for (int j = 0; j < murzik; j++)
                {
                    sharik[i, j] = ReadInt($"B[{i + 1},{j + 1}]: ");
                }
            }
        }

        //виведення початкових матриць
        Console.WriteLine("\nМатриця A:");
        PrintMatrix(barsik);

        Console.WriteLine("\nМатриця B:");
        PrintMatrix(sharik);

        //замінюємо парні стовпці A на непарні рядки B
        for (int kotik = 0; kotik < murzik; kotik++)
        {
            if ((kotik + 1) % 2 == 0) // парний стовпець
            {
                for (int simba = 0; simba < murzik; simba++)
                {
                    barsik[simba, kotik] = sharik[kotik - 1, simba];
                }
            }
        }

        //результат
        Console.WriteLine("\nРезультат (матриця A пiсля замiни):");
        PrintMatrix(barsik);

        Console.WriteLine("\nНатиснiть будь-яку клавiшу, щоб очистити консоль");
        Console.ReadKey();
        Console.Clear();
    }

    //перевірка
    static int ReadInt(string message)
    {
        int value;
        while (true)
        {
            Console.Write(message);
            if (int.TryParse(Console.ReadLine(), out value))
                return value;
            Console.WriteLine("Помилка! Введiть цiле число.");
        }
    }

    //функція для виведення матриці
    static void PrintMatrix(int[,] matrix)
    {
        int n = matrix.GetLength(0);
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                Console.Write($"{matrix[i, j],6}");
            }
            Console.WriteLine();
        }
    }
}
