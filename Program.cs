using System;
using System.Collections.Generic;

namespace OOP5
{
    interface IPrintable
    {
        void Print();
    }

    interface IBookable
    {
        bool Book();
        bool Cancel();
    }

    abstract class Ticket : IPrintable, IBookable, ICloneable
    {
        private static int Counter = 1;

        public int TicketNumber { get; set; }
        public string MovieName { get; set; }
        public double Price { get; set; }
        public bool IsBooked { get; set; }

        public Ticket(string movie, double price)
        {
            TicketNumber = Counter++;
            MovieName = movie;
            Price = price;
        }

        public virtual bool Book()
        {
            if (IsBooked)
                return false;

            IsBooked = true;
            return true;
        }

        public virtual bool Cancel()
        {
            if (!IsBooked)
                return false;

            IsBooked = false;
            return true;
        }

        public abstract void Print();

        public abstract object Clone();

        public double AfterTax()
        {
            return Price * 1.14;
        }
    }

    class StandardTicket : Ticket
    {
        public string Seat;

        public StandardTicket(string movie, double price, string seat)
            : base(movie, price)
        {
            Seat = seat;
        }

        public override void Print()
        {
            Console.WriteLine($"[Ticket #{TicketNumber}] {MovieName} | Standard | Seat: {Seat} | Price: {Price} | After Tax: {AfterTax()} | Booked: {(IsBooked ? "Yes" : "No")}");
        }

        public override object Clone()
        {
            return new StandardTicket(MovieName, Price, Seat);
        }
    }

    class VIPTicket : Ticket
    {
        public bool Lounge;
        public double Fee;

        public VIPTicket(string movie, double price, bool lounge, double fee)
            : base(movie, price)
        {
            Lounge = lounge;
            Fee = fee;
        }

        public override void Print()
        {
            Console.WriteLine($"[Ticket #{TicketNumber}] {MovieName} | VIP | Lounge: {(Lounge ? "Yes" : "No")} | Fee: {Fee} | Price: {Price} | After Tax: {AfterTax()} | Booked: {(IsBooked ? "Yes" : "No")}");
        }

        public override object Clone()
        {
            return new VIPTicket(MovieName, Price, Lounge, Fee);
        }
    }

    class IMAXTicket : Ticket
    {
        public bool Is3D;

        public IMAXTicket(string movie, double price, bool is3D)
            : base(movie, price)
        {
            Is3D = is3D;
        }

        public override void Print()
        {
            Console.WriteLine($"[Ticket #{TicketNumber}] {MovieName} | IMAX | 3D: {(Is3D ? "Yes" : "No")} | Price: {Price} | After Tax: {AfterTax()} | Booked: {(IsBooked ? "Yes" : "No")}");
        }

        public override object Clone()
        {
            return new IMAXTicket(MovieName, Price, Is3D);
        }
    }

    class Cinema
    {
        private List<IPrintable> tickets = new List<IPrintable>();

        public void Open()
        {
            Console.WriteLine("=== Cinema Opened ===");
        }

        public void Close()
        {
            Console.WriteLine("=== Cinema Closed ===");
        }

        public void AddTicket(IPrintable ticket)
        {
            tickets.Add(ticket);
        }

        public void PrintTickets()
        {
            Console.WriteLine("\n--- All Tickets ---");

            foreach (IPrintable ticket in tickets)
                ticket.Print();
        }
    }

    static class BookingHelper
    {
        public static void PrintAll(IPrintable[] items)
        {
            Console.WriteLine("\n--- BookingHelper.PrintAll ---");

            foreach (IPrintable item in items)
                item.Print();
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Cinema cinema = new Cinema();

            cinema.Open();

            StandardTicket t1 = new StandardTicket("Inception", 80, "A5");
            VIPTicket t2 = new VIPTicket("Avengers", 200, true, 50);
            IMAXTicket t3 = new IMAXTicket("Dune", 130, true);

            t1.Book();
            t2.Book();
            t3.Book();

            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            cinema.PrintTickets();

            Console.WriteLine("\n--- Clone Test ---");

            VIPTicket clone = (VIPTicket)t2.Clone();
            clone.MovieName = "Interstellar";

            Console.Write("Original : ");
            t2.Print();

            Console.Write("Clone : ");
            clone.Print();

            t1.Cancel();

            Console.WriteLine("\n--- After Cancellation ---");
            t1.Print();

            BookingHelper.PrintAll(new IPrintable[]
            {
                t1,
                t2,
                t3
            });

            cinema.Close();
        }
    }
}