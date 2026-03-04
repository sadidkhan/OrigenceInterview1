using OrigenceInterview1;

namespace Test
{
    public class UnitTest1
    {
        [Fact]
        public void TestIfGetAvailableSpotsReturns_Spots()
        {
            var service = new OrigenceInterview1.ParkingService(new OrigenceInterview1.ParkingFloor(1), new OrigenceInterview1.ParkingFloor(2));

            var availableSpots = service.GetAllAvailableParkingSpots();

            Assert.NotNull(availableSpots);
        }

        [Fact]
        public void ParkingSHouldReturnTicket()
        {
            var parkingService = new OrigenceInterview1.ParkingService(new OrigenceInterview1.ParkingFloor(1), new OrigenceInterview1.ParkingFloor(2));
            var receiptService = new OrigenceInterview1.ReceiptService(new OrigenceInterview1.BasicPricingService());

            var parkingLot = new OrigenceInterview1.ParkingLot(new OrigenceInterview1.TicketService(), parkingService, receiptService);

            var vehicle = new OrigenceInterview1.Vehicle { LicensePlate = "ABC123" };
            var ticket = parkingLot.Park(vehicle);

            Assert.NotNull(ticket);

        }
    }
}
