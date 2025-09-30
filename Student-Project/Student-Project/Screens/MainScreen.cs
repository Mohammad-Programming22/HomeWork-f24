using System;

public class clsMainScreen : clsScreen
{
    private enum enMainMenueOptions
    {
        eListStudents = 1, eAddNewStudent = 2, eDeleteStudent = 3,
        eUpdateStudent = 4, eFindStudent = 5,eExit = 6
    };

    private static short _ReadMainMenueOption()
    {
        Console.Write(string.Format("{0,-37}Choose what do you want to do? [1 to 6]? ", ""));
        short Choice = clsInputValidate.ReadShortNumberBetween(1, 6, "Enter Number between 1 to 6? ");
        return Choice;
    }

    private static void _GoBackToMainMenue()
    {
        Console.Write(string.Format("{0,-37}\n\tPress any key to go back to Main Menue...\n", ""));
        Console.ReadKey();
        ShowMainMenue();
    }

    private static void _ShowAllStudentsScreen()
    {
        StudentListScreen.ShowStudentsList();
    }

    private static void _ShowAddNewStudentsScreen()
    {
        AddNewStudentScreen.ShowAddNewStudentScreen();
    }

    private static void _ShowDeleteStudentScreen()
    {
        DeleteStudentScreen.ShowDeleteStudentScreen();
    }

    private static void _ShowUpdateStudentScreen()
    {
        UpdateStudentScreen.ShowUpdateStudentScreen();
    }

    private static void _ShowFindStudentScreen()
    {
        FindStudentScreen.ShowFindStudentScreen();
    }

    private static void _Logout()
    {
        return;
    }

    private static void _PerfromMainMenueOption(enMainMenueOptions MainMenueOption)
    {
        switch (MainMenueOption)
        {
            case enMainMenueOptions.eListStudents:
                Console.Clear();
                _ShowAllStudentsScreen();
                _GoBackToMainMenue();
                break;
            case enMainMenueOptions.eAddNewStudent:
                Console.Clear();
                _ShowAddNewStudentsScreen();
                _GoBackToMainMenue();
                break;
            case enMainMenueOptions.eDeleteStudent:
                Console.Clear();
                _ShowDeleteStudentScreen();
                _GoBackToMainMenue();
                break;
            case enMainMenueOptions.eUpdateStudent:
                Console.Clear();
                _ShowUpdateStudentScreen();
                _GoBackToMainMenue();
                break;
            case enMainMenueOptions.eFindStudent:
                Console.Clear();
                _ShowFindStudentScreen();
                _GoBackToMainMenue();
                break;
            case enMainMenueOptions.eExit:
                Console.Clear();
                _Logout();
                break;
        }
    }

    public static void ShowMainMenue()
    {
        Console.Clear();
        _DrawScreenHeader("\t\tMain Screen");

        Console.WriteLine(string.Format("{0,-37}===========================================", ""));
        Console.WriteLine(string.Format("{0,-37}\t\t\tMain Menue", ""));
        Console.WriteLine(string.Format("{0,-37}===========================================", ""));
        Console.WriteLine(string.Format("{0,-37}\t[1] Show Student List.", ""));
        Console.WriteLine(string.Format("{0,-37}\t[2] Add New Student.", ""));
        Console.WriteLine(string.Format("{0,-37}\t[3] Delete Student.", ""));
        Console.WriteLine(string.Format("{0,-37}\t[4] Update Student Info.", ""));
        Console.WriteLine(string.Format("{0,-37}\t[5] Find Student.", ""));
        Console.WriteLine(string.Format("{0,-37}\t[6] Logout.", ""));
        Console.WriteLine(string.Format("{0,-37}===========================================", ""));

        _PerfromMainMenueOption((enMainMenueOptions)_ReadMainMenueOption());
    }


}