using System;
using System.Collections.Generic;
using System.Text;

namespace OrigenceInterview1
{
    public class BasicPricingService: IPricingService
    {
        public BasicPricingService() { }

        public decimal CalculatePrice(Ticket ticket)
        {
            TimeSpan duration = DateTime.Now - ticket.EntryTime;

            //var amount = 0.00m;
            //foreach (var spot in ticket.ParkingSpot)
            //{
            //   amount += spot.ParkingRate; // Assuming each parking spot has a rate
            //}
            decimal pricePerHour = 10; // Example price per hour
            return (decimal)duration.TotalHours * pricePerHour;
        }
    }
}
