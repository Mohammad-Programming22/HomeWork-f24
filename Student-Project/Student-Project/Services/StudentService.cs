using System;
using System.Collections.Generic;
using System.Linq;

public class StudentService
{
    private readonly IDataOperations _dataOperations;

    public StudentService(IDataOperations dataOperations)
    {
        _dataOperations = dataOperations;
    }

    // دوال مساعدة محسنة
    public bool TrySaveStudent(IStudent student)
    {
        var result = student.Save();
        return result == enSaveResults.svSucceeded;
    }

    public string SaveStudentWithMessage(IStudent student)
    {
        var result = student.Save();

        switch (result)
        {
            case enSaveResults.svSucceeded:
                return "Student saved successfully!";
            case enSaveResults.svFaildEmptyObject:
                return "Error: Student information is incomplete.";
            case enSaveResults.svFaildStudentIdExists:
                return "Error: Student ID already exists.";
            default:
                return "Unknown error occurred.";
        }
    }

    public bool StudentExists(string studentId)
    {
        return _dataOperations.IsStudentExist(studentId);
    }

    public IStudent GetStudent(string studentId)
    {
        return _dataOperations.Find(studentId);
    }

    // باقي الدوال...
    public void ProcessStudents(Action<IStudent> processor)
    {
        var students = _dataOperations.GetStudentsList();
        foreach (var student in students)
        {
            processor(student);
        }
    }

    public List<IStudent> GetTopStudents(int count)
    {
        var students = _dataOperations.GetStudentsList();
        return students.OrderByDescending(s => s.Grade)
                      .Take(count)
                      .ToList();
    }

    public List<IStudent> FindStudents(Predicate<IStudent> predicate)
    {
        var students = _dataOperations.GetStudentsList();
        return students.Where(s => predicate(s)).ToList();
    }

    public double GetClassAverage()
    {
        var students = _dataOperations.GetStudentsList();
        if (students.Count == 0) return 0;

        return students.Average(s => s.Grade);
    }

    public void PrintStudentReport()
    {
        var students = _dataOperations.GetStudentsList();

        Console.WriteLine("\n=== STUDENT REPORT ===");
        Console.WriteLine($"Total Students: {students.Count}");
        Console.WriteLine($"Class Average: {GetClassAverage():F2}");
        Console.WriteLine("======================");

        ProcessStudents(student =>
        {
            Console.WriteLine($"{student.StudentId} - {student.FullName} - Grade: {student.Grade}");
        });
    }
}