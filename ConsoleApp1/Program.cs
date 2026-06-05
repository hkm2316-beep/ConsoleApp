using System;
using System.Linq;
using System.Text; 

namespace ArrayStatistics
{
    class Program
    {
        static void Main(string[] args)
        {
            // Кириліца
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine("--- Аналіз масиву ---");

            Console.Write("Введіть розмір масиву: ");
            if (!int.TryParse(Console.ReadLine(), out int size) || size <= 0)
            {
                Console.WriteLine("Помилка: потрібно ввести додатне ціле число.");
                return;
            }

            int[] numbers = new int[size];
            Random rand = new Random();

            for (int i = 0; i < numbers.Length; i++)
            {
                numbers[i] = rand.Next(1, 15); // Діапазон від 1 до 14 включно
            }

            Console.WriteLine("\nЕлементи масиву:");
            Console.WriteLine(string.Join(", ", numbers));

            // Логіка для підрахунку парних, непарних та унікальних чисел
            int evenCount = numbers.Count(x => x % 2 == 0);
            int oddCount = numbers.Count(x => x % 2 != 0);

            // Унікальні числа - ті, що зустрічаються лише один раз
            int uniqueCount = numbers.GroupBy(x => x)
                                     .Count(g => g.Count() == 1);

            Console.WriteLine("\nРезультати:");
            Console.WriteLine($"• Парних: {evenCount}");
            Console.WriteLine($"• Непарних: {oddCount}");
            Console.WriteLine($"• Унікальних (зустрічаються один раз): {uniqueCount}");

            Console.WriteLine("\nНатисніть будь-яку клавішу для завершення...");
            Console.ReadKey();
        }
    }
}