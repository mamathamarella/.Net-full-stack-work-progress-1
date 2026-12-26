
using System;

namespace VehicleRentalSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            RentalService service = new RentalService();
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n========================================");
                Console.WriteLine("     VEHICLE RENTAL MANAGEMENT SYSTEM");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Add Vehicle");
                Console.WriteLine("2. Display All Vehicles");
                Console.WriteLine("3. Display Available Vehicles");
                Console.WriteLine("4. Register Customer");
                Console.WriteLine("5. Search Vehicle");
                Console.WriteLine("6. Book Vehicle");
                Console.WriteLine("7. Return Vehicle");
                Console.WriteLine("8. Calculate Rental Bill");
                Console.WriteLine("9. Display Booking History");
                Console.WriteLine("10. Display Company Statistics");
                Console.WriteLine("11. Demonstrate OOP Concepts");
                Console.WriteLine("12. Exit");
                Console.Write("Enter your choice: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        AddVehicle(service);
                        break;
                    case "2":
                        service.DisplayAllVehicles();
                        break;
                    case "3":
                        service.DisplayAvailableVehicles();
                        break;
                    case "4":
                        RegisterCustomer(service);
                        break;
                    case "5":
                        SearchVehicle(service);
                        break;
                    case "6":
                        BookVehicle(service);
                        break;
                    case "7":
                        ReturnVehicle(service);
                        break;
                    case "8":
                        CalculateBill(service);
                        break;
                    case "9":
                        service.DisplayBookingHistory();
                        break;
                    case "10":
                        Vehicle.DisplayCompanyDetails();
                        Vehicle.DisplayStatistics();
                        break;
                    case "11":
                        DemonstrateConcepts(service);
                        break;
                    case "12":
                        running = false;
                        Console.WriteLine("Thank you for using Vehicle Rental System.");
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }
            }
        }

        static void AddVehicle(RentalService service)
        {
            Console.WriteLine("1. Car  2. Bike  3. Truck");
            Console.Write("Vehicle Type: ");

            if (!int.TryParse(Console.ReadLine(), out int type))
            {
                Console.WriteLine("Invalid type.");
                return;
            }

            Console.Write("Vehicle ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID.");
                return;
            }

            Console.Write("Vehicle Name: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Registration Number: ");
            string registration = Console.ReadLine() ?? "";

            Console.Write("Rental Price Per Day: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal price) || price <= 0)
            {
                Console.WriteLine("Invalid price.");
                return;
            }

            Vehicle vehicle;

            switch (type)
            {
                case 1:
                    Console.Write("Number of Seats: ");
                    int seats = ReadInt();

                    Console.Write("Fuel Type: ");
                    string fuel = Console.ReadLine() ?? "";

                    Console.Write("AC Available (true/false): ");
                    bool ac = ReadBool();

                    vehicle = new Car(id, name, price, registration, seats, fuel, ac);
                    break;

                case 2:
                    Console.Write("Engine Capacity: ");
                    int cc = ReadInt();

                    Console.Write("Helmet Available (true/false): ");
                    bool helmet = ReadBool();

                    Console.Write("Mileage: ");
                    decimal mileage = ReadDecimal();

                    vehicle = new Bike(id, name, price, registration, cc, helmet, mileage);
                    break;

                case 3:
                    Console.Write("Loading Capacity: ");
                    decimal capacity = ReadDecimal();

                    Console.Write("Number of Wheels: ");
                    int wheels = ReadInt();

                    Console.Write("Maximum Load: ");
                    decimal load = ReadDecimal();

                    vehicle = new Truck(id, name, price, registration, capacity, wheels, load);
                    break;

                default:
                    Console.WriteLine("Invalid vehicle type.");
                    return;
            }

            service.AddVehicle(vehicle);
        }

        static void RegisterCustomer(RentalService service)
        {
            Console.Write("Customer Name: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Email: ");
            string email = Console.ReadLine() ?? "";

            Console.Write("Phone Number: ");
            string phone = Console.ReadLine() ?? "";

            Console.Write("Age: ");
            int age = ReadInt();

            Console.Write("City: ");
            string city = Console.ReadLine() ?? "";

            Customer customer = new Customer();

            customer.RegisterCustomer(
                city: city,
                age: age,
                phoneNumber: phone,
                email: email,
                customerName: name
            );

            Console.Write("Enter 4-digit PIN: ");
            customer.CustomerPin = Console.ReadLine() ?? "";

            service.AddCustomer(customer);
        }

        static void SearchVehicle(RentalService service)
        {
            Console.WriteLine("1. Search by ID");
            Console.WriteLine("2. Search by Name");
            Console.WriteLine("3. Search by Maximum Price");
            Console.Write("Choice: ");

            string choice = Console.ReadLine() ?? "";

            if (choice == "1")
            {
                Console.Write("Vehicle ID: ");
                int id = ReadInt();

                Vehicle? vehicle = service.SearchVehicle(id);

                if (vehicle != null)
                    vehicle.DisplayVehicleDetails();
                else
                    Console.WriteLine("Vehicle not found.");
            }
            else if (choice == "2")
            {
                Console.Write("Vehicle Name: ");
                string name = Console.ReadLine() ?? "";

                Vehicle? vehicle = service.SearchVehicle(name);

                if (vehicle != null)
                    vehicle.DisplayVehicleDetails();
                else
                    Console.WriteLine("Vehicle not found.");
            }
            else if (choice == "3")
            {
                Console.Write("Maximum Price: ");
                decimal price = ReadDecimal();

                foreach (Vehicle vehicle in service.SearchVehicle(price))
                {
                    vehicle.DisplayVehicleDetails();
                }
            }
            else
            {
                Console.WriteLine("Invalid choice.");
            }
        }

        static void BookVehicle(RentalService service)
        {
            Console.Write("Vehicle ID: ");
            int id = ReadInt();

            Console.Write("Customer Name: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Rental Days: ");
            int days = ReadInt();

            Console.Write("Insurance Required (true/false): ");
            bool insurance = ReadBool();

            Console.Write("Discount Percentage: ");
            decimal discount = ReadDecimal();

            service.BookVehicle(
                vehicleId: id,
                customerName: name,
                rentalDays: days,
                insuranceRequired: insurance,
                discountPercentage: discount
            );
        }

        static void ReturnVehicle(RentalService service)
        {
            Console.Write("Booking ID: ");
            int bookingId = ReadInt();

            service.ReturnVehicle(bookingId);
        }

        static void CalculateBill(RentalService service)
        {
            Console.Write("Rental Price Per Day: ");
            decimal price = ReadDecimal();

            Console.Write("Rental Days: ");
            int days = ReadInt();

            Console.Write("Discount Percentage: ");
            decimal discount = ReadDecimal();

            decimal bill = service.CalculateBill(price, days, discount);

            Console.WriteLine($"Final Bill Including GST: Rs. {bill}");
        }

        static int ReadInt()
        {
            int value;

            while (!int.TryParse(Console.ReadLine(), out value))
            {
                Console.Write("Enter a valid integer: ");
            }

            return value;
        }

        static decimal ReadDecimal()
        {
            decimal value;

            while (!decimal.TryParse(Console.ReadLine(), out value))
            {
                Console.Write("Enter a valid amount: ");
            }

            return value;
        }

        static bool ReadBool()
        {
            bool value;

            while (!bool.TryParse(Console.ReadLine(), out value))
            {
                Console.Write("Enter true or false: ");
            }

            return value;
        }

        static void DemonstrateConcepts(RentalService service)
        {
            Console.WriteLine("\n===== TYPE CASTING =====");

            byte b = 10;
            int i = b;
            long l = i;
            double d = i;
            char ch = 'A';
            int charValue = ch;

            Console.WriteLine($"byte: {b}, int: {i}");
            Console.WriteLine($"long: {l}, double: {d}");
            Console.WriteLine($"char: {ch}, int: {charValue}");

            double decimalValue = 123.45;
            int convertedInt = (int)decimalValue;

            decimal money = 456.78m;
            int moneyInt = (int)money;

            long longValue = 123456;
            int longInt = (int)longValue;

            int ascii = 65;
            char convertedChar = (char)ascii;

            Console.WriteLine($"double to int: {convertedInt}");
            Console.WriteLine($"decimal to int: {moneyInt}");
            Console.WriteLine($"long to int: {longInt}");
            Console.WriteLine($"int to char: {convertedChar}");

            Console.WriteLine("\n===== UPCASTING AND POLYMORPHISM =====");

            Vehicle car = new Car(501, "Test Car", 1500,
                "TESTCAR", 5, "Petrol", true);

            Vehicle bike = new Bike(502, "Test Bike", 500,
                "TESTBIKE", 150, true, 45);

            Vehicle truck = new Truck(503, "Test Truck", 3000,
                "TESTTRUCK", 10, 6, 5000);

            Vehicle[] vehicles = { car, bike, truck };

            foreach (Vehicle v in vehicles)
            {
                v.DisplayVehicleDetails();
                Console.WriteLine($"Rental for 2 days: Rs. {v.CalculateRental(2)}");
            }

            Console.WriteLine("\n===== DOWNCASTING =====");

            if (car is Car actualCar)
            {
                Console.WriteLine($"Car seats: {actualCar.NumberOfSeats}");
            }

            if (bike is Bike actualBike)
            {
                Console.WriteLine($"Bike CC: {actualBike.EngineCapacity}");
            }

            if (truck is Truck actualTruck)
            {
                Console.WriteLine($"Truck load: {actualTruck.MaximumLoad}");
            }

            Console.WriteLine("\n===== METHOD OVERLOADING =====");

            Console.WriteLine(service.CalculateBill(1000));
            Console.WriteLine(service.CalculateBill(1000, 5));
            Console.WriteLine(service.CalculateBill(1000, 5, 10));

            Console.WriteLine("\n===== PARAMS PARAMETER =====");

            Console.WriteLine(RentalService.CalculateTotalAdditionalCharges());
            Console.WriteLine(RentalService.CalculateTotalAdditionalCharges(100, 200));
            Console.WriteLine(RentalService.CalculateTotalAdditionalCharges(100, 200, 300));
            Console.WriteLine(RentalService.CalculateTotalAdditionalCharges(100, 200, 300, 400, 500));

            Console.WriteLine("\n===== IN PARAMETER =====");

            decimal rent = 1500;
            Vehicle.DisplayRentalPrice(in rent);

            Console.WriteLine("\n===== OUT PARAMETER =====");

            car.CalculateRentalBill(1000, 5,
                out decimal baseAmount,
                out decimal gst,
                out decimal finalAmount);

            Console.WriteLine($"Base Amount: Rs. {baseAmount}");
            Console.WriteLine($"GST: Rs. {gst}");
            Console.WriteLine($"Final Amount: Rs. {finalAmount}");

            Console.WriteLine("\n===== COPY CONSTRUCTOR =====");

            Vehicle copiedVehicle = new Vehicle(car);
            copiedVehicle.DisplayVehicleDetails();

            Console.WriteLine("\n===== PRIVATE CONSTRUCTOR / FACTORY =====");

            RentalConfiguration configuration =
                RentalConfiguration.CreateConfiguration();

            Console.WriteLine($"GST: {configuration.GSTPercentage}%");
            Console.WriteLine($"Insurance Enabled: {configuration.InsuranceEnabled}");

            Console.WriteLine("\n===== STATIC STATISTICS =====");

            Vehicle.DisplayCompanyDetails();
            Vehicle.DisplayStatistics();
        }
    }
}
