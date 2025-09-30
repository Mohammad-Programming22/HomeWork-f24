using System;

public class clsDate
{
    private short _Day = 1;
    private short _Month = 1;
    private short _Year = 1900;

    public clsDate()
    {
        DateTime now = DateTime.Now;
        _Day = (short)now.Day;
        _Month = (short)now.Month;
        _Year = (short)now.Year;
    }

    public clsDate(string sDate)
    {
        string[] vDate = sDate.Split('/');
        _Day = short.Parse(vDate[0]);
        _Month = short.Parse(vDate[1]);
        _Year = short.Parse(vDate[2]);
    }

    public clsDate(short Day, short Month, short Year)
    {
        _Day = Day;
        _Month = Month;
        _Year = Year;
    }

    public void SetDay(short Day)
    {
        _Day = Day;
    }

    public short GetDay()
    {
        return _Day;
    }

    public short Day
    {
        get { return GetDay(); }
        set { SetDay(value); }
    }

    public void SetMonth(short Month)
    {
        _Month = Month;
    }

    public short GetMonth()
    {
        return _Month;
    }

    public short Month
    {
        get { return GetMonth(); }
        set { SetMonth(value); }
    }

    public void SetYear(short Year)
    {
        _Year = Year;
    }

    public short GetYear()
    {
        return _Year;
    }

    public short Year
    {
        get { return GetYear(); }
        set { SetYear(value); }
    }

    public void Print()
    {
        Console.WriteLine(DateToString());
    }

    public static clsDate GetSystemDate()
    {
        DateTime now = DateTime.Now;
        return new clsDate((short)now.Day, (short)now.Month, (short)now.Year);
    }

    public static string GetSystemDateTimeString()
    {
        DateTime now = DateTime.Now;
        return $"{now.Day}/{now.Month}/{now.Year} - {now.Hour}:{now.Minute}:{now.Second}";
    }

    public static bool IsValidDate(clsDate Date)
    {
        if (Date.Day < 1 || Date.Day > 31)
            return false;

        if (Date.Month < 1 || Date.Month > 12)
            return false;

        if (Date.Month == 2)
        {
            if (IsLeapYear(Date.Year))
            {
                if (Date.Day > 29)
                    return false;
            }
            else
            {
                if (Date.Day > 28)
                    return false;
            }
        }

        short DaysInMonth = NumberOfDaysInAMonth(Date.Month, Date.Year);
        if (Date.Day > DaysInMonth)
            return false;

        return true;
    }

    public bool IsValid()
    {
        return IsValidDate(this);
    }

    public static string DateToString(clsDate Date)
    {
        return $"{Date.Day}/{Date.Month}/{Date.Year}";
    }

    public string DateToString()
    {
        return DateToString(this);
    }

    public static bool IsLeapYear(short Year)
    {
        return (Year % 4 == 0 && Year % 100 != 0) || (Year % 400 == 0);
    }

    public bool IsLeapYear()
    {
        return IsLeapYear(_Year);
    }

    public static short NumberOfDaysInAMonth(short Month, short Year)
    {
        if (Month < 1 || Month > 12)
            return 0;

        int[] days = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
        return (Month == 2) ? (IsLeapYear(Year) ? (short)29 : (short)28) : (short)days[Month - 1];
    }

    public short NumberOfDaysInAMonth()
    {
        return NumberOfDaysInAMonth(_Month, _Year);
    }
}