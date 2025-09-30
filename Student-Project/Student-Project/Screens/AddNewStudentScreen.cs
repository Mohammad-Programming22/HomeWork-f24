using System;

public class AddNewStudentScreen : clsScreen
{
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

    public static void ShowAddNewStudentScreen()
    {
        _DrawScreenHeader("\t  Add New Student Screen");

        string StudentId = "";
        Console.Write("\nPlease Enter Student ID: ");
        StudentId = clsInputValidate.ReadString();

        IDataOperations dataOps = new SchoolStudent();
        while (dataOps.IsStudentExist(StudentId))
        {
            Console.Write("\nStudent ID Is Already Used, Choose another one: ");
            StudentId = clsInputValidate.ReadString();
        }

        IStudent NewStudent = dataOps.GetAddNewStudentObject(StudentId);
        _ReadStudentInfo(NewStudent);

        enSaveResults SaveResult = NewStudent.Save();

        switch (SaveResult)
        {
            case enSaveResults.svSucceeded:
                {
                    Console.WriteLine("\nStudent Addeded Successfully :-)\n");
                    _PrintStudent(NewStudent);
                    break;
                }
            case enSaveResults.svFaildEmptyObject:
                {
                    Console.WriteLine("\nError student was not saved because it's Empty");
                    break;
                }
            case enSaveResults.svFaildStudentIdExists:
                {
                    Console.WriteLine("\nError student was not saved because student ID is used!\n");
                    break;
                }
        }
    }
}