using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SydneyHotel
{
    class Program
    {
        class ReservationDetail
        {
            public string customerName { get; set; }
            public int nights { get; set; }
            public string roomService { get; set; }
            public double totalPrice { get; set; }

        }
        // calulation of room services
        //Pujan Budathoki
        static double Price(int night, string isRoomService)
        {
            double price = 0;
            if((night > 0 )&& (night <= 3))
                price = 100*night; 
            else if((night > 3 )&& (night <= 10))
                price = 80.5*night; 
            else if((night > 10 )&& (night <= 20))
                price = 75.3*night;
            //roomservice should be checked to lower yes
            if(isRoomService.ToLower()=="yes")
                return price+price*0.1;
            else
                return price;

        }
        // CHANGE 1: keep asking until the user enters a whole number from 1 to 20
        static int ReadNights()
        {
            int nights;
            Console.Write("Enter the number of nights: ");
            while (!int.TryParse(Console.ReadLine(), out nights) || nights < 1 || nights > 20)
            {
                Console.Write("Number of nights must be between 1 and 20. Enter the number of nights: ");
            }
            return nights;
        }

        // CHANGE 2: only accept "yes" or "no" for room service (any capitals)
        static string ReadRoomService()
        {
            Console.Write("Enter yes/no to indicate whether you want room service: ");
            string answer = Console.ReadLine().Trim().ToLower();
            while (answer != "yes" && answer != "no")
            {
                Console.Write("Please type yes or no: ");
                answer = Console.ReadLine().Trim().ToLower();
            }
            return answer;
        }

        static void Main(string[] args)
        {
            Console.WriteLine(".................Welcome to Sydney Hotel...............");
            Console.Write("\nEnter no. of Customer: ");
            int n = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("\n--------------------------------------------------------------------\n");

            ReservationDetail[] rd = new ReservationDetail[n];

            for(int i = 0; i < n; i++)
            {
                rd[i] = new ReservationDetail();
                Console.Write("Enter customer name: ");
                rd[i].customerName=Console.ReadLine();

                rd[i].nights = ReadNights();

                rd[i].roomService = ReadRoomService();

                rd[i].totalPrice = Price(rd[i].nights, rd[i].roomService);
                Console.WriteLine($"The total price for {rd[i].customerName} is ${rd[i].totalPrice:F2}");
                Console.WriteLine("\n--------------------------------------------------------------------");

            }
    
            var (minPrice,minindex) = rd.Select(x=>x.totalPrice).Select((m,i) => (m,i)).Min();
            var (maxPrice,maxindex) = rd.Select(x => x.totalPrice).Select((m, i) => (m, i)).Max();

            ReservationDetail maxrd = rd[maxindex];
            ReservationDetail minrd =rd[minindex];

            Console.WriteLine("\n\t\t\t\tSummary of reservation");
            Console.WriteLine("--------------------------------------------------------------------\n");
            // TASK 5: list every customer in neat, fixed-width columns
            Console.WriteLine($"{"Name",-15}{"Nights",8}{"Room service",15}{"Charge",12}");
            foreach (ReservationDetail r in rd)
            {
                Console.WriteLine($"{r.customerName,-15}{r.nights,8}{r.roomService,15}{r.totalPrice,12:F2}");
            }
            Console.WriteLine("\n--------------------------------------------------------------------\n");
            Console.WriteLine($"The customer spending most is {maxrd.customerName} ${maxrd.totalPrice:F2}");
            Console.WriteLine($"The customer spending least is {minrd.customerName} ${minrd.totalPrice:F2}");
            Console.WriteLine("Press Enter to continue....");
            Console.ReadLine();

        }
    }
}
