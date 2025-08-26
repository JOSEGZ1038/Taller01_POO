public class Time
{
    public int Hour { get; private set; }
    public int Minute { get; private set; }
    public int Second { get; private set; }
    public int Millisecond { get; private set; }

    public Time()
    {
        Hour = 0;
        Minute = 0;
        Second = 0;
        Millisecond = 0;
    }
    public Time(int hour)
    {
        Hour = NormalizeHour(hour);
        Minute = 0;
        Second = 0;
        Millisecond = 0;
    }

    public Time(int hour, int minute)
    {
        Hour = NormalizeHour(hour);
        Minute = NormalizeMinute(minute);
        Second = 0;
        Millisecond = 0;
    }

    public Time(int hour, int minute, int second)
    {
        Hour = NormalizeHour(hour);
        Minute = NormalizeMinute(minute);
        Second = NormalizeSecond(second);
        Millisecond = 0;
    }

    public Time(int hour, int minute, int second, int millisecond)
    {
        Hour = NormalizeHour(hour);
        Minute = NormalizeMinute(minute);
        Second = NormalizeSecond(second);
        Millisecond = NormalizeMillisecond(millisecond);
    }

    public int ToMilliseconds()
    {
        if (Hour < 0 || Hour > 23 || Minute < 0 || Minute > 59 || Second < 0 || Second > 59 || Millisecond < 0 || Millisecond > 999)
            return 0;
        return ((Hour * 60 * 60 + Minute * 60 + Second) * 1000) + Millisecond;
    }

    public int ToSeconds()
    {
        if (Hour < 0 || Hour > 23 || Minute < 0 || Minute > 59 || Second < 0 || Second > 59)
            return 0;
        return Hour * 3600 + Minute * 60 + Second;
    }

    public int ToMinutes()
    {
        if (Hour < 0 || Hour > 23 || Minute < 0 || Minute > 59)
            return 0;
        return Hour * 60 + Minute;
    }

    public Time Add(Time other)
    {
        int totalMs = this.ToMilliseconds() + other.ToMilliseconds();
        int ms = totalMs % 1000;
        int totalSec = totalMs / 1000;
        int sec = totalSec % 60;
        int totalMin = totalSec / 60;
        int min = totalMin % 60;
        int hr = totalMin / 60 % 24;
        return new Time(hr, min, sec, ms);

    }

    public bool IsOtherDay(Time other)
    {
        int totalMs = this.ToMilliseconds() + other.ToMilliseconds();
        return totalMs >= 24 * 60 * 60 * 1000;
    }

    public override string ToString()
    {
        string ampm = Hour < 12 ? "AM" : "PM";
        int displayHour = Hour;
        if (Hour != 0)
        {
            displayHour = Hour % 12;
            if (displayHour == 0) displayHour = 12;
        }

        return $"{displayHour:D2}:{Minute:D2}:{Second:D2}.{Millisecond:D3} {ampm}";
    }

    private int NormalizeHour(int hour)
    {
        if (hour < 0 || hour > 23)
            throw new Exception($"The hour: {hour}, is not valid.");
        return hour;
    }

    private int NormalizeMinute(int minute)
    {
        if (minute < 0 || minute > 59)
            throw new Exception($"The minute: {minute}, is not valid.");
        return minute;
    }

    private int NormalizeSecond(int second)
    {
        if (second < 0 || second > 59)
            throw new Exception($"The second: {second}, is not valid.");
        return second;
    }

    private int NormalizeMillisecond(int ms)
    {
        if (ms < 0 || ms > 999)
            throw new Exception($"The millisecond: {ms}, is not valid.");
        return ms;
    }
}




