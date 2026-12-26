using Task2HttpResponseHandler.Services;
namespace Task2HttpResponseHandler;

public class Program
{
    public static void Main()
    {
        HttpResponseService service = new();

        while (true)
        {
            Console.WriteLine("\n======================================");
            Console.WriteLine(" HTTP RESPONSE HANDLING SYSTEM");
            Console.WriteLine("======================================");
            Console.WriteLine("1. Process HTTP Response");
            Console.WriteLine("2. Display Response History");
            Console.WriteLine("3. Display Statistics");
            Console.WriteLine("4. HTTP Status Code Examples");
            Console.WriteLine("0. Exit");

            Console.Write("Enter Choice: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Invalid menu input.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    Console.Write("Enter HTTP Status Code: ");

                    if (int.TryParse(Console.ReadLine(), out int statusCode))
                    {
                        service.ProcessResponse(statusCode);
                    }
                    else
                    {
                        Console.WriteLine("Enter a valid numeric status code.");
                    }
                    break;

                case 2:
                    service.DisplayHistory();
                    break;

                case 3:
                    service.DisplayStatistics();
                    break;

                case 4:
                    service.DisplayStatusCodeExamples();
                    break;

                case 0:
                    Console.WriteLine("HTTP Response Handling System Closed.");
                    return;

                default:
                    Console.WriteLine("Invalid Choice.");
                    break;
            }
        }
    }
}
