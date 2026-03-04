using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Seesion03_OOP
{
    public class VIPTicket :Ticket
    {
        public bool LoungeAccess { get; set; }
        public decimal ServiceFee { get; } = 50;

        public VIPTicket(string movieName, decimal price, bool loungeAccess)
            : base(movieName, price + 50)
        {
            LoungeAccess = loungeAccess;
        }

        public override string ToString()
        {
            return base.ToString() +
                   $", Lounge Access: {LoungeAccess}, VIP Service Included";
        }
    }
}
