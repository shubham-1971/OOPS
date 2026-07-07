using System;

public class Booking
{
    public string CustomerName { get; set; }
    public Show Show { get; set; }
    public string SeatNumbers { get; set; }

    public Booking(string customerName, Show show, string seatNumbers)
    {
        CustomerName = customerName;
        Show = show;
        SeatNumbers = seatNumbers;
    }

    public override string ToString()
    {
        return $"Customer Name : {CustomerName} | Show : {Show} | Seat Number : {SeatNumbers}";
    }

    public void DisplayBooking()
    {
        Console.WriteLine($"Customer : {CustomerName} | Movie : {Show.MovieName} | Time : {Show.Time} | Seats : {SeatNumbers}");
    }
}