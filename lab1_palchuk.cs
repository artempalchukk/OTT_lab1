using System;
using System.Collections.Generic;

class Program
{
    // Функція обчислення відстані Хемінга між двома бітовими рядками
    static int HammingDistance(string a, string b)
    {
        int distance = 0;
        for (int i = 0; i < a.Length; i++)
        {
            if (a[i] != b[i])
                distance++;
        }
        return distance;
    }

    static void Main()
    {   
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        // Отримане кодоване повідомлення з помилками (варіант 6)
        string received = "01001010010000100111";

        // Таблиця кодування 2B5B
        Dictionary<string, string> codeBook = new Dictionary<string, string>()
        {
            {"00", "00011"},
            {"01", "01101"},
            {"10", "10110"},
            {"11", "11000"}
        };

        string correctedMessage = "";
        string decodedBits = "";

        Console.WriteLine("Отримані 5-бітні блоки:");

        // Розбиваємо повідомлення на 5-бітні блоки
        for (int i = 0; i < received.Length; i += 5)
        {
            string block = received.Substring(i, 5);
            Console.WriteLine(block);

            int minDistance = int.MaxValue;
            string bestCodeWord = "";
            string bestDataWord = "";

            // Порівнюємо блок із кожним кодовим словом
            foreach (var pair in codeBook)
            {
                string dataWord = pair.Key;
                string codeWord = pair.Value;
                int distance = HammingDistance(block, codeWord);

                // шукаємо мінімальну відстань Хемінга
                if (distance < minDistance)
                {
                    minDistance = distance;
                    bestCodeWord = codeWord;
                    bestDataWord = dataWord;
                }
            }

            // додаємо виправлений код
            correctedMessage += bestCodeWord;
            // додаємо розкодовані 2 біти
            decodedBits += bestDataWord;
        }

        Console.WriteLine("\nВиправлене кодоване повідомлення:");
        Console.WriteLine(correctedMessage);

        Console.WriteLine("\nДекодовані біти:");
        Console.WriteLine(decodedBits);

        // Перетворюємо бінарний код у ASCII символ
        int ascii = Convert.ToInt32(decodedBits, 2);
        char symbol = (char)ascii;

        Console.WriteLine("\nASCII код: " + ascii);
        Console.WriteLine("Переданий символ: " + symbol);
    }
}
