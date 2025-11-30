using System;

namespace NirvanaZodiac
{
    class Program
    {
        static void Main(string[] args)
        {
            //smellsLikeTeenSpirit тримає програму поки користувач не вийде
            bool smellsLikeTeenSpirit = true;

            while (smellsLikeTeenSpirit)
            {
                Console.Clear();
                //меню меню менюшка
                Console.WriteLine("знаки зодiаку");
                Console.WriteLine("1 - дiзнатись знак за номером");
                Console.WriteLine("2 - не хочу знати");
                Console.Write("1 - 2: ");

                string lithium = Console.ReadLine(); //lithium бере вибір користувача

                switch (lithium)
                {
                    case "1":
                        //просимо ввести номер
                        Console.Write("введи номер вiд 1 до 12: ");
                        string comeAsYouAre = Console.ReadLine(); //comeAsYouAre зберігає номер
                        int aboutAGirl;

                        //перевірка чи введено число
                        if (int.TryParse(comeAsYouAre, out aboutAGirl))
                        {
                            //якщо все норм то показує знак
                            switch (aboutAGirl)
                            {
                                case 1:
                                    Console.WriteLine("Козорiг");
                                    break;
                                case 2:
                                    Console.WriteLine("Водолiй");
                                    break;
                                case 3:
                                    Console.WriteLine("Риби");
                                    break;
                                case 4:
                                    Console.WriteLine("Овен");
                                    break;
                                case 5:
                                    Console.WriteLine("Телець");
                                    break;
                                case 6:
                                    Console.WriteLine("Близнюки");
                                    break;
                                case 7:
                                    Console.WriteLine("Рак");
                                    break;
                                case 8:
                                    Console.WriteLine("Лев");
                                    break;
                                case 9:
                                    Console.WriteLine("Дiва");
                                    break;
                                case 10:
                                    Console.WriteLine("Терези");
                                    break;
                                case 11:
                                    Console.WriteLine("Скорпiон");
                                    break;
                                case 12:
                                    Console.WriteLine("Стрiлець");
                                    break;
                                default:
                                    Console.WriteLine("такого номера нема бро");
                                    break;
                            }
                        }
                        else
                        {
                            Console.WriteLine("це не число");
                        }

                        
                        Console.WriteLine("натисни будь-яку кнопку щоб продовжити");
                        Console.ReadKey();
                        break;

                    case "2":
                        //завершує цикл
                        smellsLikeTeenSpirit = false;
                        Console.WriteLine("йо");
                        break;

                    default:
                        //коли якась істота вводить щось дивне то от
                        Console.WriteLine("невірний вибiр");
                        Console.WriteLine("натисни щось щоб спробувати знову");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}