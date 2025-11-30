using System;
using System.Linq;
using System.Text.RegularExpressions;

public class Program
{
    // набiр голосних лiтер для української мови (лише кирилиця), i замiнено на i
    private static readonly char[] zhuchka_vowels = { 'а', 'я', 'у', 'ю', 'о', 'е', 'є', 'и', 'і', 'ї' }; 
    private static bool barbos_IsPalindrome(string sharik_word)
    {
        // перетворюємо слово на нижнiй регiстр щоб iгнорувати регiстр при порiвняннi
        string murzik_normalized = sharik_word.ToLower();
        int rex_length = murzik_normalized.Length;

        for (int tuzik_i = 0; tuzik_i < rex_length / 2; tuzik_i++)
        {
            if (murzik_normalized[tuzik_i] != murzik_normalized[rex_length - 1 - tuzik_i])
            {
                return false;
            }
        }
        return true;
    }

    private static int pushok_CountConsonants(string bobik_word)
    {
        int layka_count = 0;
        // перетворюємо слово на нижнiй регiстр
        string zhulka_normalized = bobik_word.ToLower();

        foreach (char bulka_c in zhulka_normalized)
        {
            // перевiряємо чи є символ лiтерою кирилицi. Додаємо 'i' до дозволених
            if (bulka_c >= 'а' && bulka_c <= 'я' || bulka_c == 'є' || bulka_c == 'і' || bulka_c == 'ї')
            {
                // якщо це не голосна то це приголосна (iгноруємо 'ь')
                if (!zhuchka_vowels.Contains(bulka_c) && bulka_c != 'ь')
                {
                    layka_count++;
                }
            }
        }
        return layka_count;
    }

    public static void Main(string[] args)
    {
        string dog_input_text = string.Empty;
        bool cat_exit = false;

        while (!cat_exit)
        {
            Console.Clear();
            Console.WriteLine("Меню обробки тексту");
            Console.WriteLine("------------------------------------------");
            Console.WriteLine($"Поточний текст:{(string.IsNullOrEmpty(dog_input_text) ? "Текст вiдсутнiй" : dog_input_text)}");
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("1. Ввести новий текстовий рядок");
            Console.WriteLine("2. a) Видалити слова з непарною кiлькiстю приголосних лiтер");
            Console.WriteLine("3. б) Видалити з тексту всi слова-палiндроми");
            Console.WriteLine("4. Вихiд");
            Console.WriteLine("------------------------------------------");
            Console.Write("Ваш вибiр:");

            string fox_choice = Console.ReadLine();

            switch (fox_choice)
            {
                case "1":
                    Console.Clear();
                    Console.Write("Введiть текстовий рядок: ");
                    dog_input_text = Console.ReadLine();
                    Console.WriteLine("\nНатиснiть будь-яку клавiшу для повернення до меню.");
                    Console.ReadKey();
                    break;

                case "2":
                    if (string.IsNullOrEmpty(dog_input_text))
                    {
                        Console.Clear();
                        Console.WriteLine("Спочатку введiть текст (пункт 1).");
                    }
                    else
                    {
                        Console.Clear();
                        // регулярний вираз для роздiлення тексту на слова
                        string[] volk_words = Regex.Split(dog_input_text, @"\b");
                        string barbos_result_text = string.Empty;

                        foreach (string tygrik_part in volk_words)
                        {
                            // перевiряємо чи є частина справжнiм словом (а не пробiлом чи пунктуацiєю мiж словами)
                            if (Regex.IsMatch(tygrik_part, @"\p{L}+")) // перевiрка на одну або бiльше лiтер
                            {
                                int bim_consonant_count = pushok_CountConsonants(tygrik_part);

                                // залишаємо слово якщо кiлькiсть приголосних є парною (або 0)
                                if (bim_consonant_count % 2 == 0)
                                {
                                    barbos_result_text += tygrik_part;
                                }
                            }
                            else
                            {
                                // залишаємо пробiли та роздiловi знаки
                                barbos_result_text += tygrik_part;
                            }
                        }

                        dog_input_text = barbos_result_text;

                        Console.WriteLine("Слова з непарною кiлькiстю приголосних видалено.");
                    }
                    Console.WriteLine("\nНатиснiть будь-яку клавiшу для повернення до меню.");
                    Console.ReadKey();
                    break;

                case "3":
                    if (string.IsNullOrEmpty(dog_input_text))
                    {
                        Console.Clear();
                        Console.WriteLine("Спочатку введiть текст (пункт 1).");
                    }
                    else
                    {
                        Console.Clear();
                        string[] volk_words = Regex.Split(dog_input_text, @"\b");
                        string barbos_result_text = string.Empty;

                        foreach (string tygrik_part in volk_words)
                        {
                            // перевiряємо чи є частина справжнiм словом
                            if (Regex.IsMatch(tygrik_part, @"\p{L}+"))
                            {
                                // залишаємо слово якщо воно не є палiндромом
                                if (!barbos_IsPalindrome(tygrik_part))
                                {
                                    barbos_result_text += tygrik_part;
                                }
                            }
                            else
                            {
                                // залишаємо пробiли та роздiловi знаки
                                barbos_result_text += tygrik_part;
                            }
                        }

                        dog_input_text = barbos_result_text;

                        Console.WriteLine("Слова-палiндроми видалено.");
                    }
                    Console.WriteLine("\nНатиснiть будь-яку клавiшу для повернення до меню.");
                    Console.ReadKey();
                    break;

                case "4":
                    cat_exit = true;
                    Console.Clear();
                    Console.WriteLine("Дякуємо за використання! До побачення.");
                    break;

                default:
                    Console.Clear();
                    Console.WriteLine("Некоректний вибiр. Спробуйте ще раз.");
                    Console.WriteLine("\nНатиснiть будь-яку клавiшу для повернення до меню.");
                    Console.ReadKey();
                    break;
            }
        }
    }
}