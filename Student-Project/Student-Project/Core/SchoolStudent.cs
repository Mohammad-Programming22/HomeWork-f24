using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class SchoolStudent : Student, IStudent, IAcademicOperations, IDataOperations
{
    private enMode _Mode; 

    private string _StudentId;
    private string _Password;
    private float _Grade;
    private bool _MarkedForDelete = false;

    
    public SchoolStudent(enMode mode, string firstName, string lastName,
        string email, string phone, string studentId,
        string password, float grade)
        : base(firstName, lastName, email, phone)
    {
        _Mode = mode;
        _StudentId = studentId;
        _Password = password;
        _Grade = grade;
    }

    public SchoolStudent() : base("", "", "", "")
    {
        _Mode = enMode.EmptyMode;
        _StudentId = "";
        _Password = "";
        _Grade = 0;
    }

    // تنفيذ واجهة IStudent
    public string StudentId => _StudentId;
    public string FullName => base.FullName;

    public bool IsEmpty()
    {
        return (_Mode == enMode.EmptyMode);
    }

    public enSaveResults Save() 
    {
        switch (_Mode)
        {
            case enMode.EmptyMode:
                return IsEmpty() ? enSaveResults.svFaildEmptyObject : enSaveResults.svSucceeded;

            case enMode.UpdateMode:
                _Update();
                StudentEvents.NotifyStudentUpdated(this);
                return enSaveResults.svSucceeded;

            case enMode.AddNewMode:
                if (IsStudentExist(_StudentId))
                {
                    return enSaveResults.svFaildStudentIdExists;
                }
                else
                {
                    _AddNew();
                    _Mode = enMode.UpdateMode;
                    StudentEvents.NotifyStudentAdded(this);
                    return enSaveResults.svSucceeded;
                }

            default:
                return enSaveResults.svFaildEmptyObject;
        }
    }

    public bool Delete()
    {
        List<SchoolStudent> students = _LoadStudentsDataFromFile();

        for (int i = 0; i < students.Count; i++)
        {
            if (students[i].StudentId == StudentId)
            {
                students[i]._MarkedForDelete = true;
                break;
            }
        }

        _SaveStudentsDataToFile(students);
        StudentEvents.NotifyStudentDeleted(this);
        return true;
    }

    bool IStudent.IsStudentExist(string studentId)
    {
        return SchoolStudent.IsStudentExist(studentId);
    }

    // تنفيذ واجهة IAcademicOperations
    void IAcademicOperations.AddGradePoints(float points)
    {
        _Grade += points;
        Save();
    }

    bool IAcademicOperations.SubtractGradePoints(float points)
    {
        if (points > _Grade)
        {
            return false;
        }

        _Grade -= points;
        Save();
        return true;
    }

    void IAcademicOperations.TransferGradePoints(float points, IStudent destinationStudent, string teacherName)
    {
        if (points > Grade)
        {
            throw new InvalidOperationException("Not enough grade points to transfer");
        }

        ((IAcademicOperations)this).SubtractGradePoints(points);

        if (destinationStudent is SchoolStudent schoolStudent)
        {
            ((IAcademicOperations)schoolStudent).AddGradePoints(points);
        }
    }

    double IAcademicOperations.CalculateGPA()
    {
        return Grade / 20.0;
    }

    // تنفيذ واجهة IDataOperations
    List<IStudent> IDataOperations.GetStudentsList()
    {
        var students = SchoolStudent.GetStudentsList();
        return students.ConvertAll(s => (IStudent)s);
    }

    IStudent IDataOperations.Find(string studentId)
    {
        return SchoolStudent.Find(studentId);
    }

    IStudent IDataOperations.Find(string studentId, string password)
    {
        return SchoolStudent.Find(studentId, password);
    }

    IStudent IDataOperations.GetAddNewStudentObject(string studentId)
    {
        return SchoolStudent.GetAddNewStudentObject(studentId);
    }

    // الدوال المساعدة الحالية
    public bool MarkedForDeleted()
    {
        return _MarkedForDelete;
    }

    public string Password
    {
        get { return _Password; }
        set { _Password = value; }
    }

    public float Grade
    {
        get { return _Grade; }
        set { _Grade = value; }
    }

    private static SchoolStudent _ConvertLinetoStudentObject(string line, string seperator = "#//#")
    {
        string[] vStudentData = line.Split(new string[] { seperator }, StringSplitOptions.None);

        return new SchoolStudent(enMode.UpdateMode, vStudentData[0], vStudentData[1], vStudentData[2],
            vStudentData[3], vStudentData[4], vStudentData[5], float.Parse(vStudentData[6]));
    }

    private string _ConverStudentObjectToLine(string seperator = "#//#")
    {
        return $"{FirstName}{seperator}{LastName}{seperator}{Email}{seperator}" +
               $"{Phone}{seperator}{StudentId}{seperator}{Password}{seperator}{Grade}";
    }

    private static List<SchoolStudent> _LoadStudentsDataFromFile()
    {
        List<SchoolStudent> students = new List<SchoolStudent>();

        if (File.Exists("Students.txt"))
        {
            string[] lines = File.ReadAllLines("Students.txt");
            foreach (string line in lines)
            {
                SchoolStudent student = _ConvertLinetoStudentObject(line);
                students.Add(student);
            }
        }

        return students;
    }

    private static void _SaveStudentsDataToFile(List<SchoolStudent> students)
    {
        List<string> lines = new List<string>();

        foreach (SchoolStudent student in students)
        {
            if (!student.MarkedForDeleted())
            {
                lines.Add(student._ConverStudentObjectToLine());
            }
        }

        File.WriteAllLines("Students.txt", lines);
    }

    private void _Update()
    {
        List<SchoolStudent> students = _LoadStudentsDataFromFile();

        for (int i = 0; i < students.Count; i++)
        {
            if (students[i].StudentId == StudentId)
            {
                students[i] = this;
                break;
            }
        }

        _SaveStudentsDataToFile(students);
    }

    private void _AddNew()
    {
        File.AppendAllText("Students.txt", _ConverStudentObjectToLine() + Environment.NewLine);
    }

    private static SchoolStudent _GetEmptyStudentObject()
    {
        return new SchoolStudent(enMode.EmptyMode, "", "", "", "", "", "", 0);
    }

    public static SchoolStudent Find(string studentId)
    {
        if (File.Exists("Students.txt"))
        {
            string[] lines = File.ReadAllLines("Students.txt");
            foreach (string line in lines)
            {
                SchoolStudent student = _ConvertLinetoStudentObject(line);
                if (student.StudentId == studentId)
                {
                    return student;
                }
            }
        }

        return _GetEmptyStudentObject();
    }

    public static SchoolStudent Find(string studentId, string password)
    {
        if (File.Exists("Students.txt"))
        {
            string[] lines = File.ReadAllLines("Students.txt");
            foreach (string line in lines)
            {
                SchoolStudent student = _ConvertLinetoStudentObject(line);
                if (student.StudentId == studentId && student.Password == password)
                {
                    return student;
                }
            }
        }

        return _GetEmptyStudentObject();
    }

    public static bool IsStudentExist(string studentId)
    {
        SchoolStudent student = Find(studentId);
        return !student.IsEmpty();
    }

    public static SchoolStudent GetAddNewStudentObject(string studentId)
    {
        return new SchoolStudent(enMode.AddNewMode, "", "", "", "", studentId, "", 0);
    }

    public static List<SchoolStudent> GetStudentsList()
    {
        return _LoadStudentsDataFromFile();
    }

    public void AddGradePoints(double points)
    {
        _Grade += (float)points;
        Save();
    }

    public bool SubtractGradePoints(double points)
    {
        if (points > _Grade)
        {
            return false;
        }

        _Grade -= (float)points;
        Save();
        return true;
    }

    public static double GetTotalGrades()
    {
        List<SchoolStudent> students = GetStudentsList();
        return students.Sum(student => student.Grade);
    }

    bool IDataOperations.IsStudentExist(string studentId)
    {
        return SchoolStudent.IsStudentExist(studentId);
    }
}