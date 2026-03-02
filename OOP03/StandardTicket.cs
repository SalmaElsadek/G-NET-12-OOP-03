using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using OOP02;

namespace OOP03
{
    public class StandardTicket : TicketDetails
    {
        public string seatNum { get; set; }
        public StandardTicket(string movieName, decimal price, string seat) : base(movieName, price)
        {
            this.seatNum = seat;
        }
        public override string ToString() {
            return base.ToString() + $" | Seat: {seatNum}";
        }
    }
    public class VIPTicket : TicketDetails
    {
        public bool LoungeAccess { get; set; }
        public decimal ServiceFee { get; } = 50;

        public VIPTicket(string movieName, decimal price, bool lounge): base(movieName, price) { 
            LoungeAccess = lounge;
        }
        public override decimal PriceAfterTax => (Price + ServiceFee) * 1.14m;
        public override string ToString() { 
        return base.ToString() + $" | Lounge: {(LoungeAccess ? "Yes" : "No")} | Service Fee: {ServiceFee} EGP";
        }
    }
    public class IMAXTicket : TicketDetails
    {
        public bool Is3D { get; set; }

        public IMAXTicket(string movieName, decimal price, bool is3D) : base(movieName, price){
            Is3D = is3D;
        }

        public override decimal PriceAfterTax
        {
            get
            {
                decimal baseTaxed = base.PriceAfterTax;
                return  Is3D ? baseTaxed + 30 : baseTaxed;
            }
        }

        public override string ToString() {
            return base.ToString() + $" | IMAX 3D: {(Is3D ? "Yes" : "No")}";
        }
    }
}
