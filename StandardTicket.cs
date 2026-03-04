using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Seesion03_OOP
{
    public class StandardTicket : Ticket
    {
        public string SeatNumber { get; set; }

        public StandardTicket(string movieName, decimal price, string seatNumber)
            : base(movieName, price)
        {
            SeatNumber = seatNumber;
        }

        public override string ToString()
        {
            return base.ToString() + $", Seat: {SeatNumber} (Standard)";
        }
    }
}
