using System;

namespace VehicleRentalSystem
{
    public class Rental
    {
        public int BookingId { get; set; }
        public Vehicle RentedVehicle { get; set; }
        public Customer RentedCustomer { get; set; }
        public int RentalDays { get; set; }
        public decimal BaseAmount { get; set; }
        public decimal AdditionalCharges { get; set; }
        public decimal Discount { get; set; }
        public decimal GST { get; set; }
        public decimal FinalAmount { get; set; }
        public bool IsReturned { get; set; }

        public Rental(int bookingId, Vehicle vehicle, Customer customer,
            int days, decimal baseAmount, decimal additionalCharges,
            decimal discount, decimal gst, decimal finalAmount)
        {
            BookingId = bookingId;
            RentedVehicle = vehicle;
            RentedCustomer = customer;
            RentalDays = days;
            BaseAmount = baseAmount;
            AdditionalCharges = additionalCharges;
            Discount = discount;
            GST = gst;
            FinalAmount = finalAmount;
            IsReturned = false;
        }

        public void DisplayBooking()
        {
            Console.WriteLine("----------------------------------");
            Console.WriteLine($"Booking ID: {BookingId}");
            Console.WriteLine($"Customer: {RentedCustomer.CustomerName}");
            Console.WriteLine($"Vehicle: {RentedVehicle.VehicleName}");
            Console.WriteLine($"Rental Days: {RentalDays}");
            Console.WriteLine($"Base Amount: Rs. {BaseAmount}");
            Console.WriteLine($"Additional Charges: Rs. {AdditionalCharges}");
            Console.WriteLine($"Discount: Rs. {Discount}");
            Console.WriteLine($"GST: Rs. {GST}");
            Console.WriteLine($"Final Amount: Rs. {FinalAmount}");
            Console.WriteLine($"Returned: {IsReturned}");
        }
    }
}