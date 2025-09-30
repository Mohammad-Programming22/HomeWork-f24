using System;

public class clsScreen
{
    protected static void _DrawScreenHeader(string Title, string SubTitle = "")
    {
        Console.WriteLine("\t\t\t\t\t______________________________________");
        Console.WriteLine($"\n\t\t\t\t\t  {Title}");

        if (!string.IsNullOrEmpty(SubTitle))
        {
            Console.WriteLine($"\t\t\t\t\t  {SubTitle}");
        }

        Console.WriteLine("\t\t\t\t\t______________________________________\n");
        Console.Write("\t\t\t\t\t Date: ");

        clsDate date1 = new clsDate();
        date1.Print();
    }

}