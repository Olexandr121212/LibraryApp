namespace Library.Books
{
    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string Genre { get; set; }
        public bool IsBorrowed { get; set; }

        public Book(string title, string author, string genre)
        {
            Title = title;
            Author = author;
            Genre = genre;
            IsBorrowed = false;
        }

        public void DisplayInfo()
        {
            string status = IsBorrowed ? "[Немає в наявності]" : "[Доступна]";
            Console.WriteLine($"- \"{Title}\" | Автор: {Author} | Жанр: {Genre} {status}");
        }


    }
}