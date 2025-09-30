using System;

public static class clsInputValidate
{
    public static bool IsNumberBetween(int Number, int From, int To)
    {
        if (Number >= From && Number <= To)
            return true;
        else
            return false;
    }

    public static bool IsNumberBetween(float Number, float From, float To)
    {
        if (Number >= From && Number <= To)
            return true;
        else
            return false;
    }

    public static short ReadShortNumber(string ErrorMessage = "Invalid Number, Enter again\n")
    {
        short number;
        while (true)
        {
            string input = Console.ReadLine();
            if (short.TryParse(input, out number))
            {
                return number;
            }
            else
            {
                Console.Write(ErrorMessage);
            }
        }
    }

    public static short ReadShortNumberBetween(short From, short To, string ErrorMessage = "Number is not within range, Enter again:\n")
    {
        short number = ReadShortNumber();

        while (!IsNumberBetween(number, From, To))
        {
            Console.Write(ErrorMessage);
            number = ReadShortNumber();
        }
        return number;
    }

    public static float ReadFloatNumber(string ErrorMessage = "Invalid Number, Enter again\n")
    {
        float number;
        while (true)
        {
            string input = Console.ReadLine();
            if (float.TryParse(input, out number))
            {
                return number;
            }
            else
            {
                Console.Write(ErrorMessage);
            }
        }
    }

    public static string ReadString()
    {
        return Console.ReadLine()?.Trim() ?? "";
    }

    internal static int ReadIntNumber()
    {
        throw new NotImplementedException();
    }
}