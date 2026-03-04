using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Seesion03_OOP
{
    public class Ticket
    {
        private static int _totalTickets = 0;
        private static int _counter = 1;

        public string MovieName { get; set; }

        private decimal _price;
        public decimal Price
        {
            get => _price;
            set
            {
                if (value > 0)
                    _price = value;
                else
                    throw new ArgumentException("Price must be greater than 0");
            }
        }

        public int TicketId { get; }

        public Ticket(string movieName, decimal price)
        {
            MovieName = movieName;
            Price = price;
            TicketId = _counter++;

            _totalTickets++;
        }

        public decimal PriceAfterTax => Price * 1.14m;

        public static int GetTotalTickets()
        {
            return _totalTickets;
        }

        public override string ToString()
        {
            return $"ID: {TicketId}, Movie: {MovieName}, Price After Tax: {PriceAfterTax}";
        }
    }
}
