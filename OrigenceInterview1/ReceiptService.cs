using System;
using System.Collections.Generic;
using System.Text;

namespace OrigenceInterview1
{
    public class ReceiptService: IReceiptService
    {
        public IPricingService PricingService { get; }
        public ReceiptService(IPricingService pricingService) {
            PricingService = pricingService;
        }

        public Receipt GenerateReceipt(Ticket ticket)
        {
            var amount = PricingService.CalculatePrice(ticket);
            return new Receipt
            {
                TicketNumber = ticket.TicketNumber,
                ParkingSpotNumber = ticket.ParkingSpot.SpotNumber,
                EntryTime = ticket.EntryTime,
                ExitTime = DateTime.Now,
                TotalAmount = amount
            };
        }
    }
}
