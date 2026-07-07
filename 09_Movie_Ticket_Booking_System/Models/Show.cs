using System;

public class Show
{
    public string MovieName { get; set; }
    public string Time { get; set; }
    public int Rows { get; set; }
    public int Cols { get; set; }

    public int TotalSeats { get; set; }
    public int BookedSeats { get; set; }

    public char[,] SeatMatrix { get; set; }

    public Show(string movieName, string time, int rows, int cols)
    {
        MovieName = movieName;
        Time = time;
        Rows = rows;
        Cols = cols;

        TotalSeats = rows * cols;
        BookedSeats = 0;

        SeatMatrix = new char[rows, cols];

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                SeatMatrix[i, j] = 'A';
            }
        }
    }

    public override string ToString()
    {
        return $"Movie Name : {MovieName} | Time : {Time} | Total Seats : {TotalSeats} | Booked Seats : {BookedSeats}";
    }

    public void DisplaySeats()
    {
        for (int i = 0; i < Rows; i++)
        {
            for (int j = 0; j < Cols; j++)
            {
                Console.Write(SeatMatrix[i, j] + " ");
            }
            Console.WriteLine();
        }
    }
}