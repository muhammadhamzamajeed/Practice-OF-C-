
using System;

public class Parkingsystem
{
    public int timehour, timemin;
    public int leftHour, leftMin;
    public int totalTime, fee;

    public void input()
    {
        Console.Write("ENTER THE TIME CAR WAS PARKED IN HOURS: ");
        timehour = Convert.ToInt32(Console.ReadLine());

        Console.Write("ENTER THE TIME CAR WAS PARKED IN MINUTES: ");
        timemin = Convert.ToInt32(Console.ReadLine());

        Console.Write("ENTER THE TIME CAR LEFT IN HOURS: ");
        leftHour = Convert.ToInt32(Console.ReadLine());

        Console.Write("ENTER THE TIME CAR LEFT IN MINUTES: ");
        leftMin = Convert.ToInt32(Console.ReadLine());

        // Convert both times into minutes
        int entryTime = (timehour * 60) + timemin;
        int leavingTime = (leftHour * 60) + leftMin;

        // Calculate total parking duration
        totalTime = leavingTime - entryTime;

        // Support parking across midnight
        if (totalTime < 0)
        {
            totalTime += 24 * 60;
        }
    }

    public void Fee()
    {
        if (totalTime <= 0 || totalTime > 300)
        {
            fee = 0;
        }
        else
        {
            // Charge Rs. 5 for every started hour
            int hours = (totalTime + 59) / 60;
            fee = hours * 5;
        }
    }

    public static void Main()
    {
        Parkingsystem ps = new Parkingsystem();

        ps.input();

        if (ps.timehour < 0 || ps.timehour > 23 ||
            ps.leftHour < 0 || ps.leftHour > 23 ||
            ps.timemin < 0 || ps.timemin > 59 ||
            ps.leftMin < 0 || ps.leftMin > 59)
        {
            Console.WriteLine("INVALID TIME!");
            return;
        }

        ps.Fee();

        Console.WriteLine("\n------ PARKING SYSTEM ------");

        Console.WriteLine("PARKING TIME = " +
            ps.timehour + ":" + ps.timemin.ToString("D2"));

        Console.WriteLine("LEAVING TIME = " +
            ps.leftHour + ":" + ps.leftMin.ToString("D2"));

        if (ps.totalTime > 300)
        {
            Console.WriteLine(
                "CAR CANNOT BE PARKED FOR MORE THAN 5 HOURS."
            );

            Console.WriteLine("CAR WAS PARKED OUT OF LOT.");
        }
        else if (ps.totalTime <= 0)
        {
            Console.WriteLine("INVALID PARKING DURATION.");
        }
        else
        {
            Console.WriteLine("TOTAL PARKING MINUTES = " +
                ps.totalTime);

            Console.WriteLine("PARKING FEE = RS " + ps.fee);
        }
    }
}
