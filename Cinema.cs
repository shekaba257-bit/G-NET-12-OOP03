using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Seesion03_OOP
{
    internal class Cinema
    {
        public string CinemaName { get; set; }

        private Projector _projector = new Projector(); // Composition
        private Ticket[] tickets = new Ticket[20];

        public Cinema(string name)
        {
            CinemaName = name;
        }

        public void AddTicket(Ticket t)
        {
            for (int i = 0; i < tickets.Length; i++)
            {
                if (tickets[i] == null)
                {
                    tickets[i] = t;
                    return;
                }
            }

            Console.WriteLine("Cinema is full!");
        }

        public void PrintAllTickets()
        {
            foreach (var t in tickets)
            {
                if (t != null)
                    Console.WriteLine(t);
            }

            Console.WriteLine($"Total Tickets: {Ticket.GetTotalTickets()}");
        }

        public void OpenCinema()
        {
            Console.WriteLine($"Cinema {CinemaName} is opening...");
            _projector.Start();
        }

        public void CloseCinema()
        {
            Console.WriteLine($"Cinema {CinemaName} is closing...");
            _projector.Stop();
        }
    }
}
