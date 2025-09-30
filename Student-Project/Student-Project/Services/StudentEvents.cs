using System;
using System.IO;

public static class StudentEvents
{
    public delegate void StudentActionHandler(SchoolStudent student, string action);

    public static event StudentActionHandler StudentAdded;
    public static event StudentActionHandler StudentUpdated;
    public static event StudentActionHandler StudentDeleted;
    public static event StudentActionHandler StudentFound;

    public static void NotifyStudentAdded(SchoolStudent student)
    {
        StudentAdded?.Invoke(student, "Added");
        LogStudentAction(student, "ADDED");
    }

    public static void NotifyStudentUpdated(SchoolStudent student)
    {
        StudentUpdated?.Invoke(student, "Updated");
        LogStudentAction(student, "UPDATED");
    }

    public static void NotifyStudentDeleted(SchoolStudent student)
    {
        StudentDeleted?.Invoke(student, "Deleted");
        LogStudentAction(student, "DELETED");
    }

    public static void NotifyStudentFound(SchoolStudent student)
    {
        StudentFound?.Invoke(student, "Found");
        LogStudentAction(student, "FOUND");
    }

    private static void LogStudentAction(SchoolStudent student, string action)
    {
        try
        {
            string logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {action} - {student.StudentId} - {student.FullName}";
            File.AppendAllText("StudentActions.log", logEntry + Environment.NewLine);
        }
        catch (Exception ex)
        {
            // تجاهل الأخطاء في التسجيل
        }
    }
}