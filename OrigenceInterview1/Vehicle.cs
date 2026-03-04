using System;
using System.Collections.Generic;
using System.Text;

namespace OrigenceInterview1
{
    public class Vehicle
    {
        public string LicensePlate { get; set; }
        public VehicleType VehicleType { get; set; }
        public int RequiredSpotSize { get; set; }

    }

    public enum VehicleType
    {
        Car,
        Truck,
        Motorcycle
    }
}
