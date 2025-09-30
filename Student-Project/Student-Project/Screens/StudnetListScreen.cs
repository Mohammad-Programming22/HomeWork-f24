using System;
using System.Collections.Generic;

public class StudentListScreen : clsScreen
{
    private static void _PrintStudentRecordLine(IStudent student)
    {
        Console.Write(string.Format("{0,-8}| {1,-12}", "", student.StudentId));
        Console.Write(string.Format("| {0,-18}", student.FullName));
        Console.Write(string.Format("| {0,-10}", student.Phone));
        Console.Write(string.Format("| {0,-18}", student.Email));
        Console.Write(string.Format("| {0,-8}", student.Password));
        Console.Write(string.Format("| {0,-8}", student.Grade));
    }

    public static void ShowStudentsList()
    {
        IDataOperations studentService = new SchoolStudent();
        List<IStudent> students = studentService.GetStudentsList();

        string Title = "\t  Student List Screen";
        string SubTitle = "\t    (" + students.Count + ") Student(s).";

        _DrawScreenHeader(Title, SubTitle);

        Console.WriteLine("\n\t" + new string('_', 80));
        Console.WriteLine();

        Console.Write(string.Format("{0,-8}| {1,-12}", "", "Student ID"));
        Console.Write(string.Format("| {0,-18}", "Student Name"));
        Console.Write(string.Format("| {0,-10}", "Phone"));
        Console.Write(string.Format("| {0,-18}", "Email"));
        Console.Write(string.Format("| {0,-8}", "Password"));
        Console.Write(string.Format("| {0,-8}", "Grade"));
        Console.WriteLine();

        Console.WriteLine("\t" + new string('_', 80));
        Console.WriteLine();

        if (students.Count == 0)
            Console.WriteLine("\t\t\t\tNo Students Available In the System!");
        else
            foreach (IStudent student in students)
            {
                _PrintStudentRecordLine(student);
                Console.WriteLine();
            }

        Console.WriteLine("\t" + new string('_', 80));
        Console.WriteLine();
    }
}