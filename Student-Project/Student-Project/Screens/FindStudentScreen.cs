using System;

public class FindStudentScreen : clsScreen
{
    private static void _PrintStudent(IStudent student)
    {
        Console.WriteLine("\nStudent Card:");
        Console.WriteLine("___________________");
        Console.WriteLine("FirstName   : " + student.FirstName);
        Console.WriteLine("LastName    : " + student.LastName);
        Console.WriteLine("Full Name   : " + student.FullName);
        Console.WriteLine("Email       : " + student.Email);
        Console.WriteLine("Phone       : " + student.Phone);
        Console.WriteLine("Student ID  : " + student.StudentId);
        Console.WriteLine("Password    : " + student.Password);
        Console.WriteLine("Grade       : " + student.Grade);
        Console.WriteLine("___________________\n");
    }

    public static void ShowFindStudentScreen()
    {
        _DrawScreenHeader("\tFind Student Screen");

        string StudentId;
        Console.Write("\nPlease Enter Student ID: ");
        StudentId = clsInputValidate.ReadString();

        IDataOperations dataOps = new SchoolStudent();
        while (!dataOps.IsStudentExist(StudentId))
        {
            Console.Write("\nStudent ID is not found, choose another one: ");
            StudentId = clsInputValidate.ReadString();
        }

        IStudent Student1 = dataOps.Find(StudentId);

        if (!Student1.IsEmpty())
        {
            Console.WriteLine("\nStudent Found :-)\n");
            StudentEvents.NotifyStudentFound((SchoolStudent)Student1);
        }
        else
        {
            Console.WriteLine("\nStudent Was not Found :-(\n");
        }

        _PrintStudent(Student1);
    }
}