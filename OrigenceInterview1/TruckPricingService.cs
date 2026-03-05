using System;
using System.Collections.Generic;
using System.Text;

namespace OrigenceInterview1
{
    public class TruckPricingService: IPricingService
    {
        public TruckPricingService() { }

        public decimal CalculatePrice(Ticket ticket)
        {
            TimeSpan duration = DateTime.Now - ticket.EntryTime;
            decimal pricePerHour = 20; // Example price per hour for Truck
            return (decimal)duration.TotalHours * pricePerHour;
        }
    }
}
