using System.Net.Sockets;
using OOP02;

namespace OOP03
{
    class Program
    {
        static void Main(string[] args)
        {
            #region P01
            #region Q01
            /*a)Composition
             *b)Association
             *c)Inheritance
             *d)Aggregation
             *e)Dependency
             * */
            #endregion
            #region Q02
            /*
            a)a child class can access a protected field everywhere.
            You cannot access a protected field from outside the class or its children.

            b)private protected: child class can access the field in the same assembly.
            protected internal: any class in the same assembly and any child anywhere can access it.

            c)sealed class:is the class that cannot be inherited.we use it to protect logic.
            sealed method:the method is sealed to prevent further overriding down the chain.

            d)yes being sealed only restricts inheritance not instantiation.
             */
            #endregion
            #endregion
            #region Q02
            Cinema newCinema = new Cinema();
            newCinema.OpenCinema();

            newCinema.AddTicket(new StandardTicket("Inception", 120, "A-5"));
            newCinema.AddTicket(new VIPTicket("Avengers", 200, true));
            newCinema.AddTicket(new IMAXTicket("Dune", 180, false));

            newCinema.PrintAllTickets();

            Console.WriteLine("\n========== Statistics ==========");
            Console.WriteLine($"Total Tickets Created: {TicketDetails.TotalTicketsSold()}");
            Console.WriteLine($"\nBooking Ref 1: {BookingHelper.BookingReference()}");
            Console.WriteLine($"Booking Ref 2: {BookingHelper.BookingReference()}");
            decimal discount = BookingHelper.GroupDiscount(5, 100);
            Console.WriteLine($"\nGroup Discount (5 x 100 EGP): {discount} EGP (10% off)");
            newCinema.CloseCinema();
            #endregion
        }
    }
}