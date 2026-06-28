namespace Library.Members
{
    public class Member
    {
        public string Name { get; set; }
        public int TicketNumber { get; set; }

        public Member(string name, int ticketNumber)
        {
            Name = name;
            TicketNumber = ticketNumber;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"- Читач: {Name} (Квиток №: {TicketNumber})");
        }
    }
}