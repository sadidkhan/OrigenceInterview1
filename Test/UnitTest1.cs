using OrigenceInterview1;

namespace Test
{
    public class UnitTest1
    {
        [Fact]
        public void TestIfGetAvailableSpotsReturns_Spots()
        {
            List<ParkingFloor> parkingFloors = new List<ParkingFloor>
            {
                new ParkingFloor(1),
                new ParkingFloor(2)
            };
            var parkingService = new ParkingService(parkingFloors);

            var availableSpots = parkingService.GetAllAvailableParkingSpots();

            Assert.NotNull(availableSpots);
        }

        [Fact]
        public void ParkingSHouldReturnTicket()
        {
            List<ParkingFloor> parkingFloors = new List<ParkingFloor>
            {
                new ParkingFloor(1),
                new ParkingFloor(2)
            };
            var parkingService = new ParkingService(parkingFloors);
            var receiptService = new ReceiptService(new BasicPricingService());
            var ticketService = new TicketService();

            var parkingLot = new ParkingLot(ticketService, parkingService, receiptService, parkingFloors);

            var vehicle = new OrigenceInterview1.Vehicle { LicensePlate = "ABC123" };
            var ticket = parkingLot.Park(vehicle);

            Assert.NotNull(ticket);

        }
    }
}
