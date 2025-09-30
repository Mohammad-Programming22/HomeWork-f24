
public interface IStudent
{
    string StudentId { get; }
    string FirstName { get; set; }
    string LastName { get; set; }
    string Email { get; set; }
    string Phone { get; set; }
    string Password { get; set; }
    float Grade { get; set; }
    string FullName { get; }

    bool IsEmpty();
    enSaveResults Save();
    bool Delete();
    bool IsStudentExist(string studentId);
}