using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace OrigenceInterview1
{
    public class Receipt
    {
        public int ReceiptNumber { get; set; }
        public int TicketNumber { get; set; }
        public int ParkingSpotNumber { get; set; }
        public DateTime EntryTime { get; set; }
        public DateTime ExitTime { get; set; }
        public decimal TotalAmount { get; set; }
       
    }
}
