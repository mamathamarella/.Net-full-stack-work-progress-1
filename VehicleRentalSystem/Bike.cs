using System;

namespace VehicleRentalSystem
{
    public class Bike : Vehicle
    {
        public int EngineCapacity { get; set; }
        public bool HelmetAvailable { get; set; }
        public decimal Mileage { get; set; }

        public Bike() : base()
        {
            EngineCapacity = 150;
            HelmetAvailable = true;
            Mileage = 45;
        }

        public Bike(int id, string name, decimal price,
            string registration, int cc, bool helmet, decimal mileage)
            : base(id, name, price)
        {
            RegistrationNumber = registration;
            EngineCapacity = cc;
            HelmetAvailable = helmet;
            Mileage = mileage;
        }

        public override decimal CalculateRental(int days)
        {
            return base.CalculateRental(days) + 100;
        }

        public override void DisplayVehicleDetails()
        {
            base.DisplayVehicleDetails();
            Console.WriteLine($"Engine Capacity: {EngineCapacity} CC");
            Console.WriteLine($"Helmet Available: {HelmetAvailable}");
            Console.WriteLine($"Mileage: {Mileage}");
            Console.WriteLine("Helmet Charge: Rs. 100");
        }
    }
}