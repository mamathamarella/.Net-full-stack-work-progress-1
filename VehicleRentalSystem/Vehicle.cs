using System;

namespace VehicleRentalSystem
{
    public class Vehicle
    {
        protected int vehicleId;
        protected string vehicleName;
        protected string registrationNumber;
        protected decimal rentalPricePerDay;
        protected bool isAvailable;

        public static string companyName;
        public static int totalVehicles;
        public static int totalBookings;
        public static decimal totalRevenue;

        public const decimal GST_RATE = 18;
        public const int MAX_RENTAL_DAYS = 30;

        public readonly DateTime registrationDate;

        public int VehicleId => vehicleId;
        public string VehicleName { get; set; }
        public string VehicleColor { get; set; }

        public string RegistrationNumber
        {
            get => registrationNumber;
            init => registrationNumber = value;
        }

        public decimal RentalPricePerDay
        {
            get => rentalPricePerDay;
            set
            {
                if (value > 0)
                    rentalPricePerDay = value;
                else
                    Console.WriteLine("Rental price must be positive.");
            }
        }

        public bool IsAvailable
        {
            get => isAvailable;
            set => isAvailable = value;
        }

        public decimal TotalRentalAmount(int days) =>
            RentalPricePerDay * days;

        public decimal GSTAmount(int days) =>
            TotalRentalAmount(days) * GST_RATE / 100;

        static Vehicle()
        {
            companyName = "Marella Vehicle Rentals";
            totalVehicles = 0;
            totalBookings = 0;
            totalRevenue = 0;

            Console.WriteLine("Vehicle class initialized.");
        }

        public Vehicle() : this(0, "Default Vehicle", 500)
        {
            Console.WriteLine("Parameterless constructor executed.");
        }

        public Vehicle(int vehicleId, string vehicleName)
            : this(vehicleId, vehicleName, 500)
        {
            Console.WriteLine("Two-parameter constructor executed.");
        }

        public Vehicle(int vehicleId, string vehicleName,
            decimal rentalPricePerDay)
        {
            this.vehicleId = vehicleId;
            this.vehicleName = vehicleName;
            this.rentalPricePerDay = rentalPricePerDay;
            this.isAvailable = true;
            this.registrationDate = DateTime.Now;
            this.registrationNumber = "TEMP" + vehicleId;

            VehicleName = vehicleName;
            VehicleColor = "White";

            totalVehicles++;

            Console.WriteLine("Parameterized constructor executed.");
        }

        public Vehicle(Vehicle existing)
            : this(totalVehicles + 100, existing.vehicleName,
                existing.rentalPricePerDay)
        {
            VehicleColor = existing.VehicleColor;
            RegistrationNumber = "COPY" + VehicleId;
        }

        public virtual decimal CalculateRental(int days)
        {
            return rentalPricePerDay * days;
        }

        public virtual void DisplayVehicleDetails()
        {
            Console.WriteLine("----------------------------------");
            Console.WriteLine($"Vehicle ID: {VehicleId}");
            Console.WriteLine($"Name: {VehicleName}");
            Console.WriteLine($"Registration: {RegistrationNumber}");
            Console.WriteLine($"Color: {VehicleColor}");
            Console.WriteLine($"Price/Day: Rs. {RentalPricePerDay}");
            Console.WriteLine($"Available: {IsAvailable}");
            Console.WriteLine($"Registered: {registrationDate}");
        }

        public void RentVehicle()
        {
            if (IsAvailable)
            {
                IsAvailable = false;
                Console.WriteLine("Vehicle rented successfully.");
            }
            else
            {
                Console.WriteLine("Vehicle is already rented.");
            }
        }

        public void ReturnVehicle()
        {
            IsAvailable = true;
            Console.WriteLine("Vehicle returned successfully.");
        }

        public decimal CalculateRentalAmount(int days)
        {
            return CalculateRental(days);
        }

        public void UpdateRentalPrice(decimal price)
        {
            RentalPricePerDay = price;
        }

        public static decimal CalculateGST(decimal amount)
        {
            return amount * GST_RATE / 100;
        }

        public static bool ValidateRentalDays(int days)
        {
            return days > 0 && days <= MAX_RENTAL_DAYS;
        }

        public static void DisplayCompanyDetails()
        {
            Console.WriteLine($"Company: {companyName}");
            Console.WriteLine($"GST Rate: {GST_RATE}%");
            Console.WriteLine($"Maximum Rental Days: {MAX_RENTAL_DAYS}");
        }

        public static void DisplayStatistics()
        {
            Console.WriteLine($"Total Vehicles: {totalVehicles}");
            Console.WriteLine($"Total Bookings: {totalBookings}");
            Console.WriteLine($"Total Revenue: Rs. {totalRevenue}");
        }

        public void CalculateRentalBill(decimal price, int days,
            out decimal baseAmount, out decimal gst, out decimal finalAmount)
        {
            baseAmount = price * days;
            gst = CalculateGST(baseAmount);
            finalAmount = baseAmount + gst;
        }

        public static void DisplayRentalPrice(in decimal price)
        {
            Console.WriteLine($"Rental Price: Rs. {price}");
        }
    }
}
