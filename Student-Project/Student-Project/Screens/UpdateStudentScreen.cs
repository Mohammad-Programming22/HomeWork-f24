using System;

public class UpdateStudentScreen : clsScreen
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

    private static void _ReadStudentInfo(IStudent student)
    {
        Console.Write("\nEnter FirstName: ");
        student.FirstName = clsInputValidate.ReadString();

        Console.Write("\nEnter LastName: ");
        student.LastName = clsInputValidate.ReadString();

        Console.Write("\nEnter Email: ");
        student.Email = clsInputValidate.ReadString();

        Console.Write("\nEnter Phone: ");
        student.Phone = clsInputValidate.ReadString();

        Console.Write("\nEnter Password: ");
        student.Password = clsInputValidate.ReadString();

        Console.Write("\nEnter Grade: ");
        student.Grade = clsInputValidate.ReadFloatNumber();
    }

    public static void ShowUpdateStudentScreen()
    {
        _DrawScreenHeader("\tUpdate Student Screen");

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

        Console.Write("\nAre you sure you want to update this student y/n? ");
        char Answer = Console.ReadKey().KeyChar;

        if (Answer == 'y' || Answer == 'Y')
        {
            Console.WriteLine("\n\nUpdate Student Info:");
            Console.WriteLine("____________________\n");

            _ReadStudentInfo(Student1);

            enSaveResults SaveResult = Student1.Save();

            switch (SaveResult)
            {
                case enSaveResults.svSucceeded:
                    {
                        Console.WriteLine("\nStudent Updated Successfully :-)\n");
                        _PrintStudent(Student1);
                        break;
                    }
                case enSaveResults.svFaildEmptyObject:
                    {
                        Console.WriteLine("\nError student was not saved because it's Empty");
                        break;
                    }
            }
        }
    }
}