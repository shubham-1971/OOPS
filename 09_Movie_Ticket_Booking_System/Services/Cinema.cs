using System;
using System.Collections.Generic;
using System.IO;

public class Cinema
{
    public List<Show> Shows { get; set; }
    public List<Booking> Bookings { get; set; }

    public Cinema()
    {
        Shows = new List<Show>();
        Bookings = new List<Booking>();
    }

    public void AddShow(Show show)
    {
        Shows.Add(show);
    }

    public void DisplayShows()
    {
        if (Shows.Count == 0)
        {
            Console.WriteLine("No shows available");
            return;
        }

        for (int i = 0; i < Shows.Count; i++)
        {
            Show show = Shows[i];

            Console.WriteLine(
                $"Show Number : {i + 1}, Movie Name : {show.MovieName}, Time : {show.Time}, Total Seats : {show.TotalSeats}, Booked Seats : {show.BookedSeats}");

            double occupancy = (double)show.BookedSeats / show.TotalSeats * 100;

            Console.WriteLine($"Occupancy : {Math.Round(occupancy, 2)} %");
            Console.WriteLine(new string('-', 30));
        }
    }

    public void BookTicket(int showNumber, string customerName, List<(int, int)> seatNumbers)
    {
        Show show = Shows[showNumber - 1];

        foreach (var seat in seatNumbers)
        {
            int row = seat.Item1;
            int col = seat.Item2;

            if (row < 0 || row >= show.Rows)
            {
                Console.WriteLine("Invalid Row : " + row);
                return;
            }

            if (col < 0 || col >= show.Cols)
            {
                Console.WriteLine("Invalid Column : " + col);
                return;
            }

            if (show.SeatMatrix[row, col] == 'B')
            {
                Console.WriteLine($"Seat ({row},{col}) is already booked.");
                return;
            }
        }

        foreach (var seat in seatNumbers)
        {
            int row = seat.Item1;
            int col = seat.Item2;

            show.SeatMatrix[row, col] = 'B';
            show.BookedSeats++;
        }

        Booking booking = new Booking(customerName, show, SeatListToString(seatNumbers));

        Bookings.Add(booking);
        SaveBooking(booking);

        Console.WriteLine("Booking Successful");
    }

    public void CancelBooking(string customerName)
    {
        bool found = false;

        for (int i = 0; i < Bookings.Count; i++)
        {
            Booking booking = Bookings[i];

            if (booking.CustomerName == customerName)
            {
                Show show = booking.Show;

                List<(int, int)> seats = StringToSeatList(booking.SeatNumbers);

                foreach (var seat in seats)
                {
                    show.SeatMatrix[seat.Item1, seat.Item2] = 'A';
                    show.BookedSeats--;
                }

                Bookings.RemoveAt(i);

                UpdateBookingFile();

                Console.WriteLine("Booking cancelled");

                found = true;
                break;
            }
        }

        if (!found)
            Console.WriteLine("Booking Not Found");
    }

    public void SaveBooking(Booking booking)
    {
        string filename = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Data", "bookings.txt");

        using (StreamWriter sw = new StreamWriter(filename, true))
        {
            sw.WriteLine($"{booking.CustomerName},{booking.Show.MovieName},{booking.SeatNumbers}");
        }
    }

    public void UpdateBookingFile()
    {
        string filename = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Data", "bookings.txt");

        using (StreamWriter sw = new StreamWriter(filename))
        {
            foreach (Booking booking in Bookings)
            {
                sw.WriteLine($"{booking.CustomerName},{booking.Show.MovieName},{booking.SeatNumbers}");
            }
        }
    }

    public List<(int, int)> FindBestBlock(int showNumber, int n)
    {
        Show show = Shows[showNumber - 1];

        for (int row = 0; row < show.Rows; row++)
        {
            int count = 0;

            for (int col = 0; col < show.Cols; col++)
            {
                if (show.SeatMatrix[row, col] == 'A')
                    count++;
                else
                    count = 0;

                if (count == n)
                {
                    List<(int, int)> seats = new List<(int, int)>();

                    int start = col - n + 1;

                    for (int i = start; i <= col; i++)
                        seats.Add((row, i));

                    return seats;
                }
            }
        }

        return new List<(int, int)>();
    }

    public void SortShows()
    {
        int size = Shows.Count;

        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size - i - 1; j++)
            {
                Show show1 = Shows[j];
                Show show2 = Shows[j + 1];

                double occ1 = (double)show1.BookedSeats / show1.TotalSeats;
                double occ2 = (double)show2.BookedSeats / show2.TotalSeats;

                if (occ1 < occ2)
                {
                    Shows[j] = show2;
                    Shows[j + 1] = show1;
                }
            }
        }
    }

    public void DisplayBookings()
    {
        if (Bookings.Count == 0)
        {
            Console.WriteLine("No Bookings Found.");
            return;
        }

        foreach (Booking booking in Bookings)
        {
            Console.WriteLine($"Customer : {booking.CustomerName} | Movie : {booking.Show.MovieName} | Seats : {booking.SeatNumbers}");
            Console.WriteLine(new string('-', 30));
        }
    }

    public void LoadBookings()
    {
        Bookings.Clear();

        string filename = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Data", "bookings.txt");

        if (!File.Exists(filename))
        {
            Console.WriteLine("bookings.txt not found");
            return;
        }

        foreach (string line in File.ReadLines(filename))
        {
            string[] data = line.Split(new char[] { ',' }, 3);

            if (data.Length != 3)
            {
                Console.WriteLine("Invalid booking : " + line);
                continue;
            }

            string customerName = data[0];
            string movieName = data[1];

            List<(int, int)> seatNumbers = StringToSeatList(data[2]);

            Show selectedShow = null;

            foreach (Show show in Shows)
            {
                if (show.MovieName == movieName)
                {
                    selectedShow = show;
                    break;
                }
            }

            if (selectedShow == null)
            {
                Console.WriteLine("Show not found : " + movieName);
                continue;
            }

            bool valid = true;

            foreach (var seat in seatNumbers)
            {
                if (seat.Item1 < 0 || seat.Item1 >= selectedShow.Rows ||
                    seat.Item2 < 0 || seat.Item2 >= selectedShow.Cols)
                {
                    valid = false;
                    break;
                }
            }

            if (!valid)
            {
                Console.WriteLine("Invalid seat position : " + line);
                continue;
            }

            foreach (var seat in seatNumbers)
            {
                selectedShow.SeatMatrix[seat.Item1, seat.Item2] = 'B';
                selectedShow.BookedSeats++;
            }

            Bookings.Add(new Booking(customerName, selectedShow, data[2]));
        }
    }

    // ---------------- Helper Methods ----------------

    private string SeatListToString(List<(int, int)> seats)
    {
        List<string> values = new List<string>();

        foreach (var seat in seats)
            values.Add($"({seat.Item1},{seat.Item2})");

        return "[" + string.Join(",", values) + "]";
    }

    private List<(int, int)> StringToSeatList(string text)
    {
        List<(int, int)> seats = new List<(int, int)>();

        text = text.Replace("[", "").Replace("]", "").Replace("(", "").Replace(")", "");

        if (string.IsNullOrWhiteSpace(text))
            return seats;

        string[] numbers = text.Split(',');

        for (int i = 0; i < numbers.Length; i += 2)
        {
            seats.Add((int.Parse(numbers[i]), int.Parse(numbers[i + 1])));
        }

        return seats;
    }
}