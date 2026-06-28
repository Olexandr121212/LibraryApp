namespace Library.Operations
{
    using Library.Books;
    using Library.Members;

    public static class LibraryService
    {
        public static void BorrowBook(List<Book> books, List<Member> members, int ticketNumber, string bookTitle)
        {
            Member member = members.Find(m => m.TicketNumber == ticketNumber);
            if (member == null)
            {
                Console.WriteLine("Помилка: Читача з таким номером квитка не знайдено!");
                return;
            }

            Book book = books.Find(b => b.Title.Equals(bookTitle, StringComparison.OrdinalIgnoreCase));
            if (book == null)
            {
                Console.WriteLine("Помилка: Такої книги немає в бібліотеці!");
                return;
            }

            if (book.IsBorrowed)
                Console.WriteLine($"Помилка: Книгу \"{book.Title}\" вже хтось узяв.");
            else
            {
                book.IsBorrowed = true;
                Console.WriteLine($"Успіх: Читач {member.Name} взяв книгу \"{book.Title}\".");
            }
        }

        public static void ReturnBook(List<Book> books, string bookTitle)
        {
            Book book = books.Find(b => b.Title.Equals(bookTitle, StringComparison.OrdinalIgnoreCase));

            if (book == null)
            {
                Console.WriteLine("Помилка: Ця книга не належить нашій бібліотеці!");
                return;
            }

            if (!book.IsBorrowed)
                Console.WriteLine($"Книга \"{book.Title}\" вже знаходиться в бібліотеці.");
            else
            {
                book.IsBorrowed = false;
                Console.WriteLine($"Успіх: Книгу \"{book.Title}\" успішно повернуто в бібліотеку.");
            }
        }
    }
}
