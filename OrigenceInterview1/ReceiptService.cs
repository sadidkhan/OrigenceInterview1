using System;
using System.Collections.Generic;
using System.Text;

namespace OrigenceInterview1
{
    public class ReceiptService: IReceiptService
    {
        private readonly IPricingService pricingService;
        public ReceiptService(IPricingService pricingService) {
            pricingService = pricingService;
        }

        public Receipt GenerateReceipt(Ticket ticket)
        {
            return new Receipt
            {
                TicketNumber = ticket.TicketNumber,
                ParkingSpotNumber = ticket.ParkingSpot.SpotNumber,
                EntryTime = ticket.EntryTime,
                ExitTime = DateTime.Now,
                TotalAmount = pricingService.CalculatePrice(ticket)
            };
        }
    }
}
