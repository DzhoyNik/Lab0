using System.Runtime.CompilerServices;
using System.Text.Json;

namespace ConsoleApp1
{
    class Book
    {
        public string title { get; set; }
        public string author { get; set; }
        public int copies { get; set; }
        public int year { get; set; }
    }

    class Data
    {
        private List<Book> GetDataFile ()
        {
            string filePath = "Data.json";
            List<Book> books = new List<Book>();

            if (!File.Exists(filePath))
            {
                Console.WriteLine("Файл не найден");
            }

            try
            {
                string data = File.ReadAllText(filePath);
                books = JsonSerializer.Deserialize<List<Book>>(data);
                return books;
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при обработке JSON: {ex.Message}");
            }

            return books;
        }

        public void GetAuthors ()
        {
            var authors = GetDataFile().Select(book => book.author).Distinct().ToList();
            int i = 1;

            foreach (var author in authors)
            {
                Console.WriteLine($"{i++}. {author}");
            }
        }

        public void GetYears()
        {
            var years = GetDataFile().Select(book => book.year).Distinct().ToList();
            int i = 1;

            foreach (var year in years)
            {
                Console.WriteLine($"{i++}. {year}");
            }
        }

        public List<Book> FindBooksByAuthor (string author)
        {
            return GetDataFile()
                .Where(book => string.Equals(
                    book.author.Trim(),
                    author.Trim(),
                    StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public int FindCopiesByYear(int year)
        {
            return GetDataFile().Sum(book => book.year == year ? book.copies : 0);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Clear();

            while (true)
            {
                Console.WriteLine("\nСписок программ:");
                Console.WriteLine("\n1. Задание 1");
                Console.WriteLine("2. Задание 2");
                Console.WriteLine("3. Закрыть");
                Console.Write("\nВыберите программу: ");
                int userChoice = Convert.ToInt32(Console.ReadLine());

                switch (userChoice)
                {
                    case 1:
                        Console.Clear();
                        FirstTask();
                        Console.Clear();
                        continue;

                    case 2:
                        Console.Clear();
                        SecondTask();
                        Console.Clear();
                        continue;

                    case 3:
                        Environment.Exit(0);
                        break;
                }
            }
        }

        static void FirstTask ()
        {
            int speedShip = 0;
            int time = 0;
            int lengthShip = 0;
            int speedMotorBoat = 0;

            Console.Write("* Скорость корабля: ");
            speedShip = Convert.ToInt32(Console.ReadLine());

            if (speedShip == 0)
            {
                Console.WriteLine("Недопустимая скорость коробля!");
                return;
            }

            Console.Write("* Время прохождения от кормы до носа корябля: ");
            time = Convert.ToInt32(Console.ReadLine());
            Console.Write("* Длина корабля: ");
            lengthShip = Convert.ToInt32(Console.ReadLine());

            speedMotorBoat = speedShip + lengthShip / time;

            Console.WriteLine($"Скорость катера относительно воды: {speedMotorBoat}");
            Console.WriteLine("\nНажмите любую кнопку, чтобы продолжить");
            Console.ReadLine();
        }

        static void SecondTask ()
        {
            int choice;
            Data data = new Data();

            Console.WriteLine("Что Вы хотите сделать?");
            Console.WriteLine("1. Вывести данные о книге автора");
            Console.WriteLine("2. Подсчитать общее количество выпущенных экземляров за опредленный год");
            Console.Write("\nВыполнить: ");
            choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.Clear();
                    data.GetAuthors();
                    Console.Write("\nВведите ФИО автора: ");
                    string author = Console.ReadLine();

                    foreach (var book in data.FindBooksByAuthor(author))
                    {
                        Console.WriteLine($"\n* Название: {book.title}");
                        Console.WriteLine($"* Год выпуска: {book.year}");
                        Console.WriteLine($"* Количество экземпляров: {book.copies}");
                    }

                    Console.WriteLine("\nНажмите любую кнопку, чтобы продолжить");
                    Console.ReadLine();
                    break;

                case 2:
                    Console.Clear();
                    data.GetYears();
                    Console.Write("Введите год: ");
                    int year = Convert.ToInt32(Console.ReadLine());
                    Console.Write($"Количество экземляров за {year}: {data.FindCopiesByYear(year)}\n");

                    Console.WriteLine("\nНажмите любую кнопку, чтобы продолжить");
                    Console.ReadLine();
                    break;
            }
        }
    }
}
