using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrigenceInterview1
{
    public class ReceiptService: IReceiptService
    {
        private readonly IPricingService _pricingService;

        public ReceiptService(IPricingService pricingService) {
            _pricingService = pricingService;
        }

        public Receipt GenerateReceipt(Ticket ticket)
        {
            var service = GetPricingService(ticket.Vehicle);
            if (service == null) {
                service = _pricingService;
            }

            var amount = service.CalculatePrice(ticket);
            return new Receipt
            {
                TicketNumber = ticket.TicketNumber,
                ParkingSpotNumber = ticket.ParkingSpot.SpotNumber,
                EntryTime = ticket.EntryTime,
                ExitTime = DateTime.Now,
                TotalAmount = amount
            };
        }

        public IPricingService? GetPricingService(Vehicle vehicle) { 
            if (vehicle.VehicleType == VehicleType.Motorcycle)
            {
                return new MotorcyclePricingService();
            }
            else if (vehicle.VehicleType == VehicleType.Truck)
            {
                return new TruckPricingService(); ;
            }
            else
            {
                return null;
            }
        }
    }
}
