using System;
using System.Linq;

namespace VehicleRentalSystem
{
    public class Customer
    {
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string PhoneNumber { get; set; }

        private string customerPin;

        public string CustomerPin
        {
            set
            {
                if (value != null &&
                    value.Length == 4 &&
                    value.All(char.IsDigit))
                {
                    customerPin = value;
                    Console.WriteLine("PIN saved successfully.");
                }
                else
                {
                    Console.WriteLine("PIN must contain exactly 4 digits.");
                }
            }
        }

        public int Age { get; set; }
        public string City { get; set; }

        public Customer()
        {
            CustomerName = "Unknown";
            CustomerEmail = "unknown@gmail.com";
            PhoneNumber = "0000000000";
            Age = 0;
            City = "Unknown";
        }

        public Customer(string name, string email,
            string phone, int age, string city)
        {
            CustomerName = name;
            CustomerEmail = email;
            PhoneNumber = phone;
            Age = age;
            City = city;
        }

        public void RegisterCustomer(string customerName,
            string email, string phoneNumber, int age, string city)
        {
            CustomerName = customerName;
            CustomerEmail = email;
            PhoneNumber = phoneNumber;
            Age = age;
            City = city;

            Console.WriteLine("Customer registered successfully.");
        }

        public void DisplayCustomer()
        {
            Console.WriteLine($"Name: {CustomerName}");
            Console.WriteLine($"Email: {CustomerEmail}");
            Console.WriteLine($"Phone: {PhoneNumber}");
            Console.WriteLine($"Age: {Age}");
            Console.WriteLine($"City: {City}");
        }
    }
}