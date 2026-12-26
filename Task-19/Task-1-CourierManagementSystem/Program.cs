using System;
using System.Collections.Generic;
using System.Linq;

namespace CourierManagementSystem
{
    public interface ITrackable
    {
        string TrackShipment();
    }

    public interface IInsurable
    {
        decimal CalculateInsurance();
    }

    public interface IDeliverable
    {
        void Deliver();
    }

    public interface IMeasurable
    {
        double CalculateVolume();
    }

    public record Customer(int CustomerId, string Name, string Phone, string Address);

    public record TrackingDetails(int ShipmentId, string Status, DateTime UpdatedAt);

    public struct PackageDimensions : IMeasurable
    {
        public double Length;
        public double Width;
        public double Height;

        public PackageDimensions(double length, double width, double height)
        {
            Length = length;
            Width = width;
            Height = height;
        }

        public double CalculateVolume()
        {
            return Length * Width * Height;
        }

        public double CalculateVolumetricWeight()
        {
            return CalculateVolume() / 5000;
        }
    }

    public class InvalidWeightException : Exception
    {
        public InvalidWeightException(string message) : base(message) { }
    }

    public class ShipmentNotFoundException : Exception
    {
        public ShipmentNotFoundException(string message) : base(message) { }
    }

    public class InvalidDestinationException : Exception
    {
        public InvalidDestinationException(string message) : base(message) { }
    }

    public class DeliveryLimitExceededException : Exception
    {
        public DeliveryLimitExceededException(string message) : base(message) { }
    }

    public class Shipment
    {
        public int ShipmentId { get; set; }
        public string Sender { get; set; }
        public string Receiver { get; set; }
        public string Source { get; set; }
        public string Destination { get; set; }
        public decimal Weight { get; set; }
        public string Status { get; set; }

        public Shipment(int id, string sender, string receiver,
            string source, string destination, decimal weight)
        {
            ShipmentId = id;
            Sender = sender;
            Receiver = receiver;
            Source = source;
            Destination = destination;
            Weight = weight;
            Status = "Booked";
        }

        public virtual decimal CalculateDeliveryCharge()
        {
            return Weight * 50;
        }

        public virtual void DisplayDetails()
        {
            Console.WriteLine($"Shipment ID : {ShipmentId}");
            Console.WriteLine($"Sender      : {Sender}");
            Console.WriteLine($"Receiver    : {Receiver}");
            Console.WriteLine($"Source      : {Source}");
            Console.WriteLine($"Destination : {Destination}");
            Console.WriteLine($"Weight      : {Weight} kg");
            Console.WriteLine($"Status      : {Status}");
        }
    }

    public class DomesticShipment : Shipment
    {
        public DomesticShipment(int id, string sender, string receiver,
            string source, string destination, decimal weight)
            : base(id, sender, receiver, source, destination, weight) { }

        public override decimal CalculateDeliveryCharge()
        {
            return Weight * 50;
        }
    }

    public class ExpressShipment : DomesticShipment, ITrackable, IDeliverable
    {
        public ExpressShipment(int id, string sender, string receiver,
            string source, string destination, decimal weight)
            : base(id, sender, receiver, source, destination, weight) { }

        public override decimal CalculateDeliveryCharge()
        {
            return base.CalculateDeliveryCharge() + 200;
        }

        public string TrackShipment()
        {
            return $"Express Shipment {ShipmentId}: {Status}";
        }

        public void Deliver()
        {
            Status = "Delivered";
            Console.WriteLine("Express shipment delivered successfully.");
        }

        public override void DisplayDetails()
        {
            base.DisplayDetails();
            Console.WriteLine("Shipment Type: Express");
        }
    }

    public class InternationalShipment : Shipment, ITrackable, IInsurable, IDeliverable
    {
        public InternationalShipment(int id, string sender, string receiver,
            string source, string destination, decimal weight)
            : base(id, sender, receiver, source, destination, weight) { }

        public override decimal CalculateDeliveryCharge()
        {
            return Weight * 100 + 500;
        }

        public decimal CalculateInsurance()
        {
            return Weight * 20;
        }

        public string TrackShipment()
        {
            return $"International Shipment {ShipmentId}: {Status}";
        }

        public void Deliver()
        {
            Status = "Delivered";
        }

        public override void DisplayDetails()
        {
            base.DisplayDetails();
            Console.WriteLine("Shipment Type: International");
        }
    }

    public class ShipmentService
    {
        private readonly List<Shipment> shipments = new();
        private int nextId = 1001;

        public int ShipmentCount => shipments.Count;

        public Shipment BookShipment(string type, string sender,
            string receiver, string source, string destination, decimal weight)
        {
            if (weight <= 0 || weight > 50)
                throw new InvalidWeightException("Weight must be between 1 and 50 kg.");

            if (string.IsNullOrWhiteSpace(destination) ||
                source.Equals(destination, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDestinationException("Invalid shipment destination.");

            if (shipments.Count >= 20)
                throw new DeliveryLimitExceededException("Daily shipment limit exceeded.");

            Shipment shipment;

            switch (type)
            {
                case "Domestic":
                    shipment = new DomesticShipment(nextId++, sender, receiver,
                        source, destination, weight);
                    break;

                case "Express":
                    shipment = new ExpressShipment(nextId++, sender, receiver,
                        source, destination, weight);
                    break;

                case "International":
                    shipment = new InternationalShipment(nextId++, sender, receiver,
                        source, destination, weight);
                    break;

                default:
                    throw new ArgumentException("Invalid shipment type.");
            }

            shipments.Add(shipment);
            return shipment;
        }

        public Shipment FindShipment(int id)
        {
            return shipments.FirstOrDefault(s => s.ShipmentId == id)
                ?? throw new ShipmentNotFoundException("Shipment not found.");
        }

        public void DisplayAll()
        {
            if (shipments.Count == 0)
            {
                Console.WriteLine("No shipments available.");
                return;
            }

            foreach (Shipment shipment in shipments)
            {
                Console.WriteLine("---------------------------");
                shipment.DisplayDetails();
            }
        }

        public decimal CalculateCharges(decimal weight)
        {
            return weight * 50;
        }

        public decimal CalculateCharges(decimal weight, decimal distance)
        {
            return weight * 50 + distance * 5;
        }

        public decimal CalculateCharges(decimal weight, decimal distance, decimal insurance)
        {
            return weight * 50 + distance * 5 + insurance;
        }

        public void CancelShipment(int id)
        {
            Shipment shipment = FindShipment(id);
            shipment.Status = "Cancelled";
            Console.WriteLine("Shipment cancelled.");
        }

        public void UpdateStatus(int id, string status)
        {
            Shipment shipment = FindShipment(id);
            shipment.Status = status;
            Console.WriteLine("Shipment status updated.");
        }

        public void Statistics()
        {
            int total = shipments.Count;
            int delivered = shipments.Count(s => s.Status == "Delivered");
            int cancelled = shipments.Count(s => s.Status == "Cancelled");

            Console.WriteLine($"Total Shipments : {total}");
            Console.WriteLine($"Delivered      : {delivered}");
            Console.WriteLine($"Cancelled      : {cancelled}");
            Console.WriteLine($"Pending        : {total - delivered - cancelled}");
        Console.WriteLine($"Average Weight : {(total > 0 ? shipments.Average(s => s.Weight) : 0):F2} kg");
        Console.WriteLine($"Total Charges  : ₹{shipments.Sum(s => s.CalculateDeliveryCharge()):F2}");
        (int totalCount, int deliveredCount) = (total, delivered);
        Console.WriteLine($"Tuple Statistics: Total={totalCount}, Delivered={deliveredCount}");
    }
    }

    public static class Program
    {
        static readonly ShipmentService service = new();
        static readonly List<Customer> customers = new();

        static string ReadText(string message)
        {
            Console.Write(message);
            return Console.ReadLine() ?? "";
        }

        static decimal ReadDecimal(string message)
        {
            while (true)
            {
                Console.Write(message);

                if (decimal.TryParse(Console.ReadLine(), out decimal value))
                    return value;

                Console.WriteLine("Enter a valid number.");
            }
        }

        static int ReadInt(string message)
        {
            while (true)
            {
                Console.Write(message);

                if (int.TryParse(Console.ReadLine(), out int value))
                    return value;

                Console.WriteLine("Enter a valid integer.");
            }
        }

        static void RegisterCustomer()
        {
            int id = customers.Count + 1;

            Customer customer = new Customer(
                id,
                ReadText("Customer Name: "),
                ReadText("Phone Number: "),
                ReadText("Address: ")
            );

            customers.Add(customer);

            Console.WriteLine("Customer Registered Successfully.");
            Console.WriteLine(customer);
        }

        static void BookShipment(string type)
        {
            try
            {
                string sender = ReadText("Sender Name: ");
                string receiver = ReadText("Receiver Name: ");
                string source = ReadText("Source City: ");
                string destination = ReadText("Destination City: ");
                decimal weight = ReadDecimal("Package Weight (kg): ");

                Shipment shipment = service.BookShipment(
                    type, sender, receiver, source, destination, weight);

                decimal charge = shipment.CalculateDeliveryCharge();
                decimal insurance = shipment is IInsurable insurable
                    ? insurable.CalculateInsurance()
                    : 100;

                decimal subtotal = charge + insurance;
                decimal gst = subtotal * 0.18m;
                decimal finalAmount = subtotal + gst;

                var bill = (Subtotal: subtotal, GST: gst, FinalAmount: finalAmount);

                Console.WriteLine("\nSHIPMENT BOOKED SUCCESSFULLY");
                shipment.DisplayDetails();

                Console.WriteLine("\n----- BILL -----");
                Console.WriteLine($"Delivery Charge : ₹{charge:F2}");
                Console.WriteLine($"Insurance       : ₹{insurance:F2}");
                Console.WriteLine($"Subtotal        : ₹{bill.Subtotal:F2}");
                Console.WriteLine($"GST 18%         : ₹{bill.GST:F2}");
                Console.WriteLine($"Final Amount    : ₹{bill.FinalAmount:F2}");
            }
            catch (InvalidWeightException ex)
            {
                Console.WriteLine($"Weight Error: {ex.Message}");
            }
            catch (InvalidDestinationException ex)
            {
                Console.WriteLine($"Destination Error: {ex.Message}");
            }
            catch (DeliveryLimitExceededException ex)
            {
                Console.WriteLine($"Limit Error: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Input Error: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Booking operation completed.");
            }
        }

        static void TrackShipment()
        {
            try
            {
                int id = ReadInt("Enter Shipment ID: ");
                Shipment shipment = service.FindShipment(id);

                if (shipment is ITrackable trackable)
                    Console.WriteLine(trackable.TrackShipment());
                else
                    Console.WriteLine($"Shipment {id}: {shipment.Status}");
            }
            catch (ShipmentNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        static void CalculateCharges()
        {
            decimal weight = ReadDecimal("Enter Weight: ");
            decimal distance = ReadDecimal("Enter Distance: ");
            decimal insurance = ReadDecimal("Enter Insurance: ");

            Console.WriteLine($"Weight Charges        : ₹{service.CalculateCharges(weight):F2}");
            Console.WriteLine($"Weight + Distance     : ₹{service.CalculateCharges(weight, distance):F2}");
            Console.WriteLine($"All Charges           : ₹{service.CalculateCharges(weight, distance, insurance):F2}");
        }

        static void PackageDimensionsDemo()
        {
            double length = (double)ReadDecimal("Length (cm): ");
            double width = (double)ReadDecimal("Width (cm): ");
            double height = (double)ReadDecimal("Height (cm): ");

            PackageDimensions package = new(length, width, height);

            Console.WriteLine($"Volume: {package.CalculateVolume():F2} cm³");
            Console.WriteLine($"Volumetric Weight: {package.CalculateVolumetricWeight():F2} kg");

            PackageDimensions copy = package;
            copy.Length = 100;

            Console.WriteLine($"Original Length: {package.Length}");
            Console.WriteLine($"Copied Length: {copy.Length}");
        }

        static void UpdateStatus()
        {
            try
            {
                int id = ReadInt("Shipment ID: ");
                Console.WriteLine("1. In Transit");
                Console.WriteLine("2. Out for Delivery");
                Console.WriteLine("3. Delivered");

                int choice = ReadInt("Select Status: ");

                string status = choice switch
                {
                    1 => "In Transit",
                    2 => "Out for Delivery",
                    3 => "Delivered",
                    _ => throw new ArgumentException("Invalid status.")
                };

                service.UpdateStatus(id, status);
            }
            catch (ShipmentNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        static void DynamicDemo()
        {
            dynamic value = 100;
            Console.WriteLine($"Value: {value}, Type: {value.GetType()}");

            value = "Courier System";
            Console.WriteLine($"Value: {value}, Type: {value.GetType()}");

            value = new TrackingDetails(1001, "In Transit", DateTime.Now);
            Console.WriteLine(value);

            value = true;
            Console.WriteLine($"Value: {value}, Type: {value.GetType()}");

            try
            {
                value.InvalidMember();
            }
            catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException ex)
            {
                Console.WriteLine($"Runtime Binding Error: {ex.Message}");
            }
        }

        static void ExceptionDemo()
        {
            Console.WriteLine("\nBuilt-in Exception Demonstration");

            try
            {
                int number = int.Parse("ABC");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"FormatException: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Format exception handling completed.");
            }

            try
            {
                int result = 10 / int.Parse("0");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"DivideByZeroException: {ex.Message}");
            }

            try
            {
                int[] numbers = { 10, 20 };
                Console.WriteLine(numbers[5]);
            }
            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine($"IndexOutOfRangeException: {ex.Message}");
            }

            try
            {
                string text = null!;
                Console.WriteLine(text.Length);
            }
            catch (NullReferenceException ex)
            {
                Console.WriteLine($"NullReferenceException: {ex.Message}");
            }

            try
            {
                System.IO.File.ReadAllText("missing-file.txt");
            }
            catch (System.IO.FileNotFoundException ex)
            {
                Console.WriteLine($"FileNotFoundException: {ex.Message}");
            }

            try
            {
                throw new ArgumentException("Sample invalid argument.");
            }
            catch (ArgumentException ex) when (ex.Message.Contains("invalid"))
            {
                Console.WriteLine($"Exception Filter: {ex.Message}");
            }
        }

        public static void Main()
        {
            while (true)
            {
                Console.WriteLine("\n===== COURIER MANAGEMENT SYSTEM =====");
                Console.WriteLine("1. Register Customer");
                Console.WriteLine("2. Book Domestic Shipment");
                Console.WriteLine("3. Book International Shipment");
                Console.WriteLine("4. Book Express Shipment");
                Console.WriteLine("5. Display All Shipments");
                Console.WriteLine("6. Track Shipment");
                Console.WriteLine("7. Calculate Charges");
                Console.WriteLine("8. Package Dimensions");
                Console.WriteLine("9. Update Shipment Status");
                Console.WriteLine("10. Cancel Shipment");
                Console.WriteLine("11. Statistics");
                Console.WriteLine("12. Dynamic Demo");
                Console.WriteLine("13. Exception Demo");
                Console.WriteLine("0. Exit");

                int choice = ReadInt("Enter Choice: ");

                switch (choice)
                {
                    case 1:
                        RegisterCustomer();
                        break;
                    case 2:
                        BookShipment("Domestic");
                        break;
                    case 3:
                        BookShipment("International");
                        break;
                    case 4:
                        BookShipment("Express");
                        break;
                    case 5:
                        service.DisplayAll();
                        break;
                    case 6:
                        TrackShipment();
                        break;
                    case 7:
                        CalculateCharges();
                        break;
                    case 8:
                        PackageDimensionsDemo();
                        break;
                    case 9:
                        UpdateStatus();
                        break;
                    case 10:
                        try
                        {
                            service.CancelShipment(ReadInt("Shipment ID: "));
                        }
                        catch (ShipmentNotFoundException ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        break;
                    case 11:
                        service.Statistics();
                        break;
                    case 12:
                        DynamicDemo();
                        break;
                    case 13:
                        ExceptionDemo();
                        break;
                    case 0:
                        Console.WriteLine("Courier Management System Closed.");
                        return;
                    default:
                        Console.WriteLine("Invalid Choice.");
                        break;
                }
            }
        }
    }
}