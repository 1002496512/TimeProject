
class MyTime
{
    public int Hour { get; set; }
    public int Minute { get; set; }

    // Inside your MyTime class
    public MyTime(int hour, int minute)
    {
        this.Hour = hour + (minute / 60);
        this.Minute = minute % 60;
        this.Hour = this.Hour % 24;
    }
    public override string ToString()
    {
        return $"{Hour:D2}:{Minute:D2}";
    }

    public bool IfEnoughTime(MyTime other, int duration)
    {
        int thisTotalMinutes = Hour * 60 + Minute;
        int otherTotalMinutes = other.Hour * 60 + other.Minute;
        return Math.Abs(thisTotalMinutes - otherTotalMinutes) >= duration;
    }

    public bool IfSameTime(MyTime other)
    {
        return Hour == other.Hour && Minute == other.Minute;
    }
}

class AppointmentTime : MyTime
{
    public int Duration { get; set; }

    public AppointmentTime(MyTime time, int duration) : base(time.Hour, time.Minute)
    {
        Duration = duration;
    }
}

class AppointmentManager
{
    private MyTime[] workTimes; // Array of all work times
    private AppointmentTime[] appointmentTimes; // Array of existing appointments

    public AppointmentManager(MyTime[] workTimes, AppointmentTime[] appointmentTimes)
    {
        this.workTimes = workTimes;
        this.appointmentTimes = appointmentTimes;
    }
}

class Program
{
    public static MyTime[] GetAvailableTimes(MyTime[] workTimes, AppointmentTime[] existingAppointments, int appointmentDuration)
    {
        //  Create a temp array for potential results
        MyTime[] tempResults = new MyTime[workTimes.Length];
        int count = 0;

        for (int i = 0; i < workTimes.Length; i++)
        {
            MyTime currentWorkTime = workTimes[i];
            int startMin = currentWorkTime.Hour * 60 + currentWorkTime.Minute;
            int endMin = startMin + appointmentDuration;

            bool isBlocked = false;

            // if this time overlaps with any existing appointment
            for (int j = 0; j < existingAppointments.Length && isBlocked==false; j++)
            {
                AppointmentTime appt = existingAppointments[j];
                int apptStart = appt.Hour * 60 + appt.Minute;
                int apptEnd = apptStart + appt.Duration;

                // Overlap 
                if (startMin < apptEnd && endMin > apptStart)
                    isBlocked = true;
            }

            if (!isBlocked)
            {
                // if the duration is is enough work time
                bool hasContinuousWorkTime = false;
                for (int k = 0; k < workTimes.Length; k++)
                {
                    int workBlock = workTimes[k].Hour * 60 + workTimes[k].Minute;
                    if (workBlock >= endMin - 10)
                    {
                        hasContinuousWorkTime = true;
                        break;
                    }
                }

                if (hasContinuousWorkTime)
                {
                    tempResults[count] = currentWorkTime;
                    count++;
                }
            }
        }

        // return only the ok times
        MyTime[] finalAvailableTimes = new MyTime[count];
        for (int i = 0; i < count; i++)
        {
            finalAvailableTimes[i] = tempResults[i];
        }

        return finalAvailableTimes;
    }

    static void Main(string[] args)
    {
        int x = (19 - 9) * 6;
        MyTime[] workTimes = new MyTime[x];
        for (int i = 0; i < workTimes.Length; i++)
        {
            int hour = 9 + (i / 6);
            int minute = (i % 6) * 10;
            workTimes[i] = new MyTime(hour, minute);
        }

        AppointmentTime[] appointmentTimes = new AppointmentTime[]
        {
            new AppointmentTime(new MyTime(9, 0), 20),   // 09:00 to 09:20
            new AppointmentTime(new MyTime(9, 35), 20),  // 09:30 to 09:55
            new AppointmentTime(new MyTime(9, 55), 30),  // 09:55 to 10:20
            new AppointmentTime(new MyTime(10, 40), 30), // 10:40 to 11:20
            new AppointmentTime(new MyTime(11, 20), 40), // 11:20 to 12:00
            new AppointmentTime(new MyTime(13, 30), 50), // 13:30 to 14:00
        };

        MyTime[] myTimes = GetAvailableTimes(workTimes, appointmentTimes, 50);
        foreach (var time in myTimes)
        {
            Console.WriteLine(time);
        }
    }
}
