using System;
using System.Collections.Generic;
using System.Text;

namespace OrigenceInterview1
{
    public class MotorcyclePricingService: IPricingService
    {
        public MotorcyclePricingService() { }
        public decimal CalculatePrice(Ticket ticket)
        {
            TimeSpan duration = DateTime.Now - ticket.EntryTime;
            decimal pricePerHour = 5; // Example price per hour for motorcycles
            return (decimal)duration.TotalHours * pricePerHour;
        }
    }
}
