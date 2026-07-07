using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Cinema cinema = new Cinema();

        Show show1 = new Show("Avengers", "10:00 AM", 5, 6);
        Show show2 = new Show("Bahubali", "2:00 PM", 5, 6);
        Show show3 = new Show("Pushpa", "6:00 PM", 5, 6);

        cinema.AddShow(show1);
        cinema.AddShow(show2);
        cinema.AddShow(show3);

        cinema.LoadBookings();

        while (true)
        {
            Console.WriteLine("\n========== MOVIE BOOKING SYSTEM ==========");
            Console.WriteLine("1. Display Shows");
            Console.WriteLine("2. Display Seats");
            Console.WriteLine("3. Book Ticket");
            Console.WriteLine("4. Cancel Booking");
            Console.WriteLine("5. Find Best Block");
            Console.WriteLine("6. Sort Shows By Occupancy");
            Console.WriteLine("7. Display Bookings");
            Console.WriteLine("8. Exit");

            Console.Write("Enter choice : ");
            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    cinema.DisplayShows();
                    break;

                case 2:
                    cinema.DisplayShows();

                    Console.Write("Enter show number : ");
                    int showNumber = Convert.ToInt32(Console.ReadLine());

                    cinema.Shows[showNumber - 1].DisplaySeats();
                    break;

                case 3:
                    cinema.DisplayShows();

                    Console.Write("Enter show number : ");
                    showNumber = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Enter customer name : ");
                    string customer = Console.ReadLine();

                    Console.Write("How many seats : ");
                    int count = Convert.ToInt32(Console.ReadLine());

                    List<(int, int)> seats = new List<(int, int)>();

                    for (int i = 0; i < count; i++)
                    {
                        Console.WriteLine($"Seat {i + 1}");

                        Console.Write("Row : ");
                        int row = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Column : ");
                        int col = Convert.ToInt32(Console.ReadLine());

                        seats.Add((row, col));
                    }

                    cinema.BookTicket(showNumber, customer, seats);
                    break;

                case 4:
                    Console.Write("Enter customer name : ");
                    string name = Console.ReadLine();

                    cinema.CancelBooking(name);
                    break;

                case 5:
                    cinema.DisplayShows();

                    Console.Write("Enter show number : ");
                    showNumber = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Number of consecutive seats : ");
                    int n = Convert.ToInt32(Console.ReadLine());

                    List<(int, int)> bestSeats = cinema.FindBestBlock(showNumber, n);

                    if (bestSeats.Count == 0)
                    {
                        Console.WriteLine("No consecutive seats found.");
                    }
                    else
                    {
                        Console.Write("Best Block : ");

                        foreach (var seat in bestSeats)
                        {
                            Console.Write($"({seat.Item1},{seat.Item2}) ");
                        }

                        Console.WriteLine();
                    }

                    break;

                case 6:
                    cinema.SortShows();
                    Console.WriteLine("Shows Sorted Successfully.");
                    break;

                case 7:
                    cinema.DisplayBookings();
                    break;

                case 8:
                    Console.WriteLine("Thank You");
                    return;

                default:
                    Console.WriteLine("Invalid Choice");
                    break;
            }
        }
    }
}