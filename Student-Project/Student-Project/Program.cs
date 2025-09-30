using System;

namespace Student_Project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // تسجيل معالجي الأحداث
            RegisterEventHandlers();

            clsMainScreen.ShowMainMenue();
        }

        static void RegisterEventHandlers()
        {
            // معالج event إضافة طالب
            StudentEvents.StudentAdded += (student, action) =>
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n[EVENT] Student {student.FullName} ({student.StudentId}) was {action} successfully!");
                Console.ResetColor();
            };

            // معالج event تحديث طالب
            StudentEvents.StudentUpdated += (student, action) =>
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n[EVENT] Student {student.FullName} ({student.StudentId}) was {action} successfully!");
                Console.ResetColor();
            };

            // معالج event حذف طالب
            StudentEvents.StudentDeleted += (student, action) =>
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[EVENT] Student {student.FullName} ({student.StudentId}) was {action} successfully!");
                Console.ResetColor();
            };

            // معالج event البحث عن طالب
            StudentEvents.StudentFound += (student, action) =>
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine($"\n[EVENT] Student {student.FullName} ({student.StudentId}) was {action} in the system!");
                Console.ResetColor();
            };
        }
    }
}