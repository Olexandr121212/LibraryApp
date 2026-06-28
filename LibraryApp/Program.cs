using Library.Books;
using Library.Members;
using Library.Operations;

namespace LibraryApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            List<Book> books = new List<Book>
            {
                new Book("1984", "George Orwell", "Dystopian"),
                new Book("The Witcher", "Andrzej Sapkowski", "Fantasy"),
                new Book("C# in Depth", "Jon Skeet", "Programming")
            };

            List<Member> members = new List<Member>
            {
                new Member("Alex", 101),
                new Member("Max", 102)
            };

            bool keepRunning = true;

            while (keepRunning)
            {
                Console.Clear();
                Console.WriteLine(" 1. Показати всі книги");
                Console.WriteLine(" 2. Показати членів бібліотеки");
                Console.WriteLine(" 3. Взяти книгу");
                Console.WriteLine(" 4. Повернути книгу");
                Console.WriteLine(" 5. Вийти");
                Console.Write("> ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Clear();
                        Console.WriteLine("--- Список книг у бібліотеці ---");
                        foreach (var book in books)
                            book.DisplayInfo();
                        Console.WriteLine("\nНатисніть будь-яку клавішу...");
                        Console.ReadKey();
                        break;

                    case "2":
                        Console.Clear();
                        Console.WriteLine("--- Члени бібліотеки ---");
                        foreach (var member in members)
                            member.DisplayInfo();
                        Console.WriteLine("\nНатисніть будь-яку клавішу...");
                        Console.ReadKey();
                        break;

                    case "3":
                        Console.Clear();
                        Console.Write("Введіть номер квитка читача: ");
                        if (int.TryParse(Console.ReadLine(), out int memberIdBorrow))
                        {
                            Console.Write("Введіть назву книги: ");
                            string bookTitleBorrow = Console.ReadLine();

                            LibraryService.BorrowBook(books, members, memberIdBorrow, bookTitleBorrow);
                        }
                        else
                            Console.WriteLine("Некоректний номер квитка");
                        Console.ReadKey();
                        break;

                    case "4":
                        Console.Clear();
                        Console.Write("Введіть назву книги, яку повертають: ");
                        string bookTitleReturn = Console.ReadLine();

                        LibraryService.ReturnBook(books, bookTitleReturn);
                        Console.ReadKey();
                        break;

                    case "5":
                        keepRunning = false;
                        break;

                    default:
                        Console.WriteLine("\nНеправильний вибір!");
                        Thread.Sleep(1200);
                        break;
                }
            }
        }
    }
}
