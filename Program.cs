using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//Surname: Mudzingiri CC
//Student No: 2029123607
namespace Question_1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string sAnotherTicket="";
            int Tickets = 1;
            int TotalTickets =0;
            double TotalCost = 0;
            int iCounter = 1;
            while (sAnotherTicket!="no")
            {
                Console.Write("Enter number of tickets: ");
                Tickets = int.Parse(Console.ReadLine());

                
                if (Tickets<1)
                {
                    Console.WriteLine("Invalid input.Enter a value greater than 0");
                }

                else if (Tickets>10)
                {
                    Console.WriteLine("Only 10 Tickets can be booked to reach the limit."+"\nMaximum Ticket limit reached.");
                }
                

                Console.Write("Do want to add other tickets? (yes/no): ");
                sAnotherTicket = Console.ReadLine();
                


                TotalTickets += Tickets;
                iCounter++;




            }

            TotalCost = TotalTickets * 50;
            double Average = TotalTickets/iCounter;

            Console.WriteLine();
            Console.WriteLine("Total tickets booked: "+TotalTickets.ToString());
            Console.WriteLine("Total cost: "+"R"+TotalCost.ToString());
            Console.WriteLine("Average Tickets per transaction: "+Average.ToString("F1"));



            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
