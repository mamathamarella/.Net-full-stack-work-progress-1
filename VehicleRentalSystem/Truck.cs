using System;

namespace VehicleRentalSystem
{
    public class Truck : Vehicle
    {
        public decimal LoadingCapacity { get; set; }
        public int NumberOfWheels { get; set; }
        public decimal MaximumLoad { get; set; }

        public Truck() : base()
        {
            LoadingCapacity = 5;
            NumberOfWheels = 6;
            MaximumLoad = 5000;
        }

        public Truck(int id, string name, decimal price,
            string registration, decimal capacity, int wheels, decimal load)
            : base(id, name, price)
        {
            RegistrationNumber = registration;
            LoadingCapacity = capacity;
            NumberOfWheels = wheels;
            MaximumLoad = load;
        }

        public override decimal CalculateRental(int days)
        {
            return base.CalculateRental(days) + 1000;
        }

        public override void DisplayVehicleDetails()
        {
            base.DisplayVehicleDetails();
            Console.WriteLine($"Loading Capacity: {LoadingCapacity}");
            Console.WriteLine($"Wheels: {NumberOfWheels}");
            Console.WriteLine($"Maximum Load: {MaximumLoad}");
            Console.WriteLine("Loading Charge: Rs. 1000");
        }
    }
}