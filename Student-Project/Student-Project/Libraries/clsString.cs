using System;
using System.Collections.Generic;

public class clsString
{
    private string _Value;

    public clsString()
    {
        _Value = "";
    }

    public clsString(string Value)
    {
        _Value = Value;
    }

    public void SetValue(string Value)
    {
        _Value = Value;
    }

    public string GetValue()
    {
        return _Value;
    }

    public string Value
    {
        get { return GetValue(); }
        set { SetValue(value); }
    }

    public static short Length(string S1)
    {
        return (short)S1.Length;
    }

    public short Length()
    {
        return (short)_Value.Length;
    }

    public static List<string> Split(string S1, string Delim)
    {
        List<string> vString = new List<string>();
        int pos = 0;
        string sWord;

        while ((pos = S1.IndexOf(Delim)) != -1)
        {
            sWord = S1.Substring(0, pos);
            if (sWord != "")
            {
                vString.Add(sWord);
            }

            S1 = S1.Substring(pos + Delim.Length);
        }

        if (S1 != "")
        {
            vString.Add(S1);
        }

        return vString;
    }

    public List<string> Split(string Delim)
    {
        return Split(_Value, Delim);
    }

    public static string TrimLeft(string S1)
    {
        for (short i = 0; i < S1.Length; i++)
        {
            if (S1[i] != ' ')
            {
                return S1.Substring(i, S1.Length - i);
            }
        }
        return "";
    }

    public void TrimLeft()
    {
        _Value = TrimLeft(_Value);
    }

    public static string TrimRight(string S1)
    {
        for (short i = (short)(S1.Length - 1); i >= 0; i--)
        {
            if (S1[i] != ' ')
            {
                return S1.Substring(0, i + 1);
            }
        }
        return "";
    }

    public void TrimRight()
    {
        _Value = TrimRight(_Value);
    }

    public static string Trim(string S1)
    {
        return TrimLeft(TrimRight(S1));
    }

    public void Trim()
    {
        _Value = Trim(_Value);
    }

    public static string JoinString(List<string> vString, string Delim)
    {
        return string.Join(Delim, vString);
    }
}