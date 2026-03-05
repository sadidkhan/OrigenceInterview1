// See https://aka.ms/new-console-template for more information
using Microsoft.Extensions.DependencyInjection;
using OrigenceInterview1;

Console.WriteLine("Hello, World!");

var services = new ServiceCollection();
services.AddSingleton(new ParkingFloor(1));
services.AddSingleton(new ParkingFloor(2));
services.AddScoped<IPricingService, BasicPricingService>();
//services.AddScoped<MotorcyclePricingService>();
//services.AddScoped<TruckPricingService>();
services.AddScoped<IReceiptService, ReceiptService>();
services.AddScoped<IParkingService, ParkingService>();
services.AddScoped<ITicketService, TicketService>();
services.AddScoped<ParkingLot>();

var serviceProvider = services.BuildServiceProvider();
var parkingLot = serviceProvider.GetRequiredService<ParkingLot>();
var availableSpots = parkingLot.GetAvailableParkingSpots();
var ticket = parkingLot.Park(new Vehicle { LicensePlate = "ABC123", VehicleType= VehicleType.Truck });
var availableSpotsAfterParking = parkingLot.GetAvailableParkingSpots();
var receipt = parkingLot.Leave(ticket);





