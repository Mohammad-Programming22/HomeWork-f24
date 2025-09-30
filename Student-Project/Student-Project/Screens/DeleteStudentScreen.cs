using System;

public class DeleteStudentScreen : clsScreen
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

    public static void ShowDeleteStudentScreen()
    {
        _DrawScreenHeader("\tDelete Student Screen");

        string StudentId = "";
        Console.Write("\nPlease Enter Student ID: ");
        StudentId = clsInputValidate.ReadString();

        IDataOperations dataOps = new SchoolStudent();
        while (!dataOps.IsStudentExist(StudentId))
        {
            Console.Write("\nStudent ID is not found, choose another one: ");
            StudentId = clsInputValidate.ReadString();
        }

        IStudent Student1 = dataOps.Find(StudentId);
        _PrintStudent(Student1);

        Console.Write("\nAre you sure you want to delete this student y/n? ");
        char Answer = Console.ReadKey().KeyChar;

        if (Answer == 'y' || Answer == 'Y')
        {
            if (Student1.Delete())
            {
                Console.WriteLine("\nStudent Deleted Successfully :-)\n");
                _PrintStudent(Student1);
            }
            else
            {
                Console.WriteLine("\nError Student Was not Deleted\n");
            }
        }
    }
}