using System;
using System.Linq;

class Program
{
    static void Main()
    {
        int[] numbers = { 50, 10, 40, 20, 30, 15, 5 };

        while (true)
        {
            Console.Clear();

            Console.WriteLine("Linq Array");
            Console.WriteLine("1. Where() - Фильтрация");
            Console.WriteLine("2. Select() - Преобразование");
            Console.WriteLine("3. OrderBy() - По возрастанию");
            Console.WriteLine("4. OrderByDescending() - По убыванию");
            Console.WriteLine("5. First() - Первый элемент");
            Console.WriteLine("6. Last() - Последний элемент");
            Console.WriteLine("0. Выход");

            Console.Write("\nВыберите действие: ");
            string choice = Console.ReadLine();

            Console.WriteLine("\nИсходный массив: " + string.Join(", ", numbers));
            Console.WriteLine();

            switch(choice)
            {
                case "1":
                    var filtered = numbers.Where(number => number > 20);

                    Console.WriteLine("Числа больше 20:");
                    Console.WriteLine(string.Join(", ", filtered));
                    break;

                case "2":
                    var doubled = numbers.Select(number => number * 2);

                    Console.WriteLine("Числа, умноженные на 2:");
                    Console.WriteLine(string.Join(", ", doubled));
                    break;

                case "3":
                    var ascending = numbers.OrderBy(number => number);

                    Console.WriteLine("Сортировка по возрастанию:");
                    Console.WriteLine(string.Join(", ", ascending));
                    break;

                case "4":
                    var descending = numbers.OrderByDescending(number => number);

                    Console.WriteLine("Сортировка по убыванию:");
                    Console.WriteLine(string.Join(", ", descending));
                    break;

                case "5":
                    Console.WriteLine("Первый элемент: " + numbers.First());
                    break;

                case "6":
                    Console.WriteLine("Последний элемент: " + numbers.Last());
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Неверный пункт меню!");
                    break;
            }

            Console.WriteLine("\nНажмите enter чтобы продолжить..");
            Console.ReadLine();
        }
    }
}
