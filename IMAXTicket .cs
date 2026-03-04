using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Seesion03_OOP
{
    public sealed class IMAXTicket : Ticket
    {
        public bool Is3D { get; set; }

        public IMAXTicket(string movieName, decimal price, bool is3D)
            : base(movieName, is3D ? price + 30 : price)
        {
            Is3D = is3D;
        }

        public override string ToString()
        {
            return base.ToString() +
                   $", IMAX {(Is3D ? "3D" : "2D")}";
        }
    }
}
