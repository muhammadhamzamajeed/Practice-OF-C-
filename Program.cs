using System;
public class Parkingsystem {
    public int timehour, timemin, totalTime,fee,leftHour,leftMin;
    public  void input()
    {
        Console.Write("ENTER THE TIME CAR WAS PARKED IN HOURS : ");
         timehour = Convert.ToInt32(Console.ReadLine());
        Console.Write("ENTER THE TIME CAR WAS PARKED IN MINUTES : ");
        timemin = Convert.ToInt32(Console.ReadLine());
        totalTime = timehour + (timemin / 60);
        Console.Write("ENTER THE TOTAL TIME THE CAR LEFT IN HOURS :  ");
        leftHour = Convert.ToInt32(Console.ReadLine());
        Console.Write("ENTER THE TOTAL TIME THE CAR LEFT IN MINUTES : ");
        leftMin = Convert.ToInt32(Console.ReadLine());
        totalTime = (leftHour - timehour) + ((leftMin - timemin) / 60);

    }
    public void Fee()
    {
        if (totalTime <= 1) { fee = 5; }
        else if (totalTime > 1 && totalTime <= 2){fee = 10;}
        else if (totalTime > 2 && totalTime <= 3){fee = 15;}
        else if (totalTime> 3 && totalTime <= 4)
        {fee = 20;}
        else if (totalTime > 4 && totalTime < 5)
        {fee = 25;}
        else if  (totalTime==5){fee = 30;}
        else { fee = 0; }
        
    }
    public static void Main()
    {
        Parkingsystem ps = new Parkingsystem();
        ps.input();
        ps.Fee();
        if (ps.totalTime <=5)
        {
            Console.WriteLine("--------------------------Parking System-----------------------");
            Console.WriteLine("                 PARKING TIME=" + ps.timehour + ":" + ps.timemin);
            Console.WriteLine("                 LEAVING TIME=" + ps.leftHour + ":" + ps.leftMin);
            Console.WriteLine("                 PARKING FEE=RS " + ps.fee);
        }
        else
        {
            Console.WriteLine("AS PER COMPANY POLICIES ANY CAR CANNOT BE PARKED FOR MORE THAN 5 HOURS ");
            Console.WriteLine("                 SO THE CAR WAS PARKED OUT OF LOT");
        }
    }







}


