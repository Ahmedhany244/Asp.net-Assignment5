using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{

    internal class Ticket
    {
        public string movieName;
        public Type type;
        public Seat seat;
        private decimal price;
        public decimal Price
        {
            get
            {
                return price;
            }
            set
            {
                price = value;
            }
        }

         public Ticket(string movieName,Type type, Seat seat, decimal price)
        {
            this.movieName = movieName;
            this.type = type;
            this.seat = seat;
            this.price = price;


        }

        public Ticket(string movieName):this(movieName,Type.Standard,new Seat('A',1),50)
        {

        }
        public decimal CalcTotal( double taxPercent)
        {
            return price + (price *(decimal) taxPercent / 100);
        }
        public void ApplyDiscount(ref double discountAmount)
        {
            if (discountAmount > 0 && (decimal)discountAmount <= Price)
            {
                Price -= (decimal)discountAmount;
                discountAmount = 0;
            }
        }
        public void PrintTicket(double taxPercent, double discountBefore, double discountAfter)
        {
            
            Console.WriteLine("Ticket Info");
            Console.WriteLine();
            Console.WriteLine("=");
            Console.WriteLine();
            Console.WriteLine($"Movie : {movieName}");
            Console.WriteLine();
            Console.WriteLine($"Type : {type}");
            Console.WriteLine();
            Console.WriteLine($"Seat : {seat.Row}{seat.Number}");
            Console.WriteLine();
            Console.WriteLine($"Price : {Price:0.00}");
            Console.WriteLine();
            Console.WriteLine($"Total ({taxPercent}% tax): {CalcTotal(taxPercent):0.00}");
            Console.WriteLine();
            Console.WriteLine("="); 
            Console.WriteLine();

            Console.WriteLine("After Discount");
            ApplyDiscount(ref discountAfter);
            Console.WriteLine();
            Console.WriteLine($"Discount Before: {discountBefore:0.00}");
            Console.WriteLine();
            Console.WriteLine($"Discount After : {discountAfter:0.00}");
            Console.WriteLine();
            Console.WriteLine($"Movie : {movieName}");
            Console.WriteLine();
            Console.WriteLine($"Type : {type}");
            Console.WriteLine();
            Console.WriteLine($"Seat : {seat.Row}{seat.Number}");
            Console.WriteLine();
            Console.WriteLine($"Price : {Price:0.00}");
            Console.WriteLine();
            Console.WriteLine($"Total ({taxPercent}% tax): {(CalcTotal(taxPercent)):0.00}");
        }
    }
}
