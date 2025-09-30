using System;
using System.Collections.Generic;

public class AdvancedOperationsScreen : clsScreen
{
    public static void ShowAdvancedOperations()
    {
        _DrawScreenHeader("Advanced Student Operations");

        IDataOperations studentService = new SchoolStudent();
        var service = new StudentService(studentService);

        while (true)
        {
            Console.WriteLine("\n1. View Top Students");
            Console.WriteLine("2. Find Students by Condition");
            Console.WriteLine("3. Class Statistics");
            Console.WriteLine("4. Back to Main Menu");
            Console.Write("\nChoose an option: ");

            var choice = clsInputValidate.ReadString();

            switch (choice)
            {
                case "1":
                    ShowTopStudents(service);
                    break;
                case "2":
                    FindStudents(service);
                    break;
                case "3":
                    ShowClassStatistics(service);
                    break;
                case "4":
                    return;
                default:
                    Console.WriteLine("Invalid option!");
                    break;
            }
        }
    }

    private static void ShowTopStudents(StudentService service)
    {
        Console.Write("\nEnter number of top students to show: ");
        int count = clsInputValidate.ReadIntNumber();

        var topStudents = service.GetTopStudents(count);

        Console.WriteLine($"\nTop {count} Students:");
        Console.WriteLine(new string('-', 50));

        foreach (var student in topStudents)
        {
            Console.WriteLine($"{student.StudentId} - {student.FullName} - Grade: {student.Grade}");
        }
    }

    private static void FindStudents(StudentService service)
    {
        Console.WriteLine("\nFind students with grade greater than: ");
        float minGrade = clsInputValidate.ReadFloatNumber();

        var students = service.FindStudents(s => s.Grade >= minGrade);

        Console.WriteLine($"\nStudents with grade >= {minGrade}:");
        Console.WriteLine(new string('-', 50));

        foreach (var student in students)
        {
            Console.WriteLine($"{student.StudentId} - {student.FullName} - Grade: {student.Grade}");
        }
    }

    private static void ShowClassStatistics(StudentService service)
    {
        service.PrintStudentReport();
    }
}