using System;
using System.Collections.Generic;
using System.Text;

namespace OrigenceInterview1
{
    public class Ticket
    {
        public int TicketNumber { get; set; }
        public ParkingSpot ParkingSpot { get; set; }
        public DateTime EntryTime { get; set; }
        public DateTime OutTime { get; set; }
        = DateTime.Now;

        public Vehicle Vehicle { get; set; }

    }
}
