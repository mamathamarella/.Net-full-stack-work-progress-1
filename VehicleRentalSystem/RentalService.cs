using System;
using System.Collections.Generic;
using System.Linq;

namespace VehicleRentalSystem
{
    public class RentalService
    {
        private readonly List<Vehicle> vehicles = new();
        private readonly List<Customer> customers = new();
        private readonly List<Rental> rentals = new();

        private int nextBookingId = 1001;

        public List<Vehicle> GetVehicles() => vehicles;
        public List<Customer> GetCustomers() => customers;
        public List<Rental> GetRentals() => rentals;

        public void AddVehicle(Vehicle vehicle)
        {
            vehicles.Add(vehicle);
            Console.WriteLine("Vehicle added successfully!");
        }

        public void AddCustomer(Customer customer)
        {
            customers.Add(customer);
            Console.WriteLine("Customer registered successfully!");
        }

        public void DisplayAllVehicles()
        {
            if (vehicles.Count == 0)
            {
                Console.WriteLine("No vehicles available.");
                return;
            }

            foreach (Vehicle vehicle in vehicles)
            {
                vehicle.DisplayVehicleDetails();
                Console.WriteLine("----------------------------------------");
            }
        }

        public void DisplayAvailableVehicles()
        {
            List<Vehicle> availableVehicles =
                vehicles.Where(v => v.IsAvailable).ToList();

            if (availableVehicles.Count == 0)
            {
                Console.WriteLine("No available vehicles.");
                return;
            }

            foreach (Vehicle vehicle in availableVehicles)
            {
                vehicle.DisplayVehicleDetails();
                Console.WriteLine("----------------------------------------");
            }
        }

        public Vehicle? SearchVehicle(int vehicleId)
        {
            return vehicles.FirstOrDefault(v => v.VehicleId == vehicleId);
        }

        public Vehicle? SearchVehicle(string vehicleName)
        {
            return vehicles.FirstOrDefault(v =>
                v.VehicleName.Contains(
                    vehicleName,
                    StringComparison.OrdinalIgnoreCase));
        }

        public List<Vehicle> SearchVehicle(decimal maximumRentalPrice)
        {
            return vehicles
                .Where(v => v.RentalPricePerDay <= maximumRentalPrice)
                .ToList();
        }

        public void DisplaySearchResults(List<Vehicle> results)
        {
            if (results.Count == 0)
            {
                Console.WriteLine("No vehicles found.");
                return;
            }

            foreach (Vehicle vehicle in results)
            {
                vehicle.DisplayVehicleDetails();
                Console.WriteLine("----------------------------------------");
            }
        }

        public decimal CalculateBill(decimal price)
        {
            return price + Vehicle.CalculateGST(price);
        }

        public decimal CalculateBill(decimal price, int days)
        {
            decimal amount = price * days;
            return amount + Vehicle.CalculateGST(amount);
        }

        public decimal CalculateBill(decimal price, int days, decimal discount)
        {
            decimal amount = price * days;
            decimal discountAmount = amount * discount / 100;
            decimal taxableAmount = amount - discountAmount;
            decimal gst = Vehicle.CalculateGST(taxableAmount);

            return taxableAmount + gst;
        }

        public void DisplayBooking(int bookingId, string customerName)
        {
            Console.WriteLine($"Booking ID: {bookingId}");
            Console.WriteLine($"Customer Name: {customerName}");
        }

        public void DisplayBooking(string customerName, int bookingId)
        {
            DisplayBooking(bookingId, customerName);
        }

        public void BookVehicle(
            int vehicleId,
            string customerName,
            int rentalDays = 1,
            bool insuranceRequired = false,
            decimal discountPercentage = 0)
        {
            Vehicle? vehicle = vehicles.FirstOrDefault(
                v => v.VehicleId == vehicleId);

            if (vehicle == null)
            {
                Console.WriteLine("Vehicle not found.");
                return;
            }

            if (!vehicle.IsAvailable)
            {
                Console.WriteLine("Vehicle is already rented.");
                return;
            }

            if (!Vehicle.ValidateRentalDays(rentalDays))
            {
                Console.WriteLine("Invalid rental days.");
                return;
            }

            if (discountPercentage < 0 || discountPercentage > 100)
            {
                Console.WriteLine("Discount must be between 0 and 100.");
                return;
            }

            Customer? customer = customers.FirstOrDefault(
                c => c.CustomerName.Equals(
                    customerName,
                    StringComparison.OrdinalIgnoreCase));

            if (customer == null)
            {
                Console.WriteLine("Customer not found. Register customer first.");
                return;
            }

            decimal baseAmount = vehicle.CalculateRental(rentalDays);

            decimal additionalCharges = 0;

            if (insuranceRequired)
                additionalCharges += 500;

            decimal subtotal = baseAmount + additionalCharges;
            decimal discountAmount = subtotal * discountPercentage / 100;
            decimal taxableAmount = subtotal - discountAmount;
            decimal gstAmount = Vehicle.CalculateGST(taxableAmount);
            decimal finalAmount = taxableAmount + gstAmount;

            Rental rental = new Rental(
                nextBookingId++,
                vehicle,
                customer,
                rentalDays,
                baseAmount,
                additionalCharges,
                discountAmount,
                gstAmount,
                finalAmount);

            rentals.Add(rental);
            vehicle.RentVehicle();

            Vehicle.totalBookings++;
            Vehicle.totalRevenue += finalAmount;

            Console.WriteLine("\n========== RENTAL INVOICE ==========");
            Console.WriteLine($"Booking ID       : {rental.BookingId}");
            Console.WriteLine($"Customer Name    : {customerName}");
            Console.WriteLine($"Vehicle Name     : {vehicle.VehicleName}");
            Console.WriteLine($"Rental Days      : {rentalDays}");
            Console.WriteLine($"Base Amount      : Rs. {baseAmount}");
            Console.WriteLine($"Extra Charges    : Rs. {additionalCharges}");
            Console.WriteLine($"Discount         : Rs. {discountAmount}");
            Console.WriteLine($"GST              : Rs. {gstAmount}");
            Console.WriteLine($"Final Amount     : Rs. {finalAmount}");
            Console.WriteLine("Vehicle Booked Successfully!");
            Console.WriteLine("===================================");
        }

        public void ReturnVehicle(int bookingId)
        {
            Rental? rental = rentals.FirstOrDefault(
                r => r.BookingId == bookingId);

            if (rental == null)
            {
                Console.WriteLine("Booking not found.");
                return;
            }

            if (rental.IsReturned)
            {
                Console.WriteLine("Vehicle already returned.");
                return;
            }

            rental.RentedVehicle.ReturnVehicle();
            rental.IsReturned = true;

            Console.WriteLine("Vehicle returned successfully!");
        }

        public void DisplayBookingHistory()
        {
            if (rentals.Count == 0)
            {
                Console.WriteLine("No booking history found.");
                return;
            }

            foreach (Rental rental in rentals)
            {
                Console.WriteLine($"Booking ID: {rental.BookingId}");
                Console.WriteLine($"Customer: {rental.RentedCustomer.CustomerName}");
                Console.WriteLine($"Vehicle: {rental.RentedVehicle.VehicleName}");
                Console.WriteLine($"Amount: Rs. {rental.FinalAmount}");
                Console.WriteLine($"Returned: {rental.IsReturned}");
                Console.WriteLine("----------------------------------------");
            }
        }

        public void DisplayStatistics()
        {
            Console.WriteLine("\n========== COMPANY STATISTICS ==========");
            Console.WriteLine($"Total Vehicles : {vehicles.Count}");
            Console.WriteLine($"Total Bookings : {Vehicle.totalBookings}");
            Console.WriteLine($"Total Revenue  : Rs. {Vehicle.totalRevenue}");
            Console.WriteLine("=======================================");
        }

        public static void CalculateRentalBill(
            decimal rentalPrice,
            int rentalDays,
            out decimal baseAmount,
            out decimal gstAmount,
            out decimal finalAmount)
        {
            baseAmount = rentalPrice * rentalDays;
            gstAmount = Vehicle.CalculateGST(baseAmount);
            finalAmount = baseAmount + gstAmount;
        }

        public static void DisplayRentalPrice(in decimal rentalPrice)
        {
            Console.WriteLine($"Rental Price Per Day: Rs. {rentalPrice}");
        }

        public static decimal CalculateTotalAdditionalCharges(params decimal[] charges)
        {
            return charges.Sum();
        }
    }
}