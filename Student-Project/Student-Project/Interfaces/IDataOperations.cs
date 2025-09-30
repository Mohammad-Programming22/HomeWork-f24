using System.Collections.Generic;

public interface IDataOperations
{
    List<IStudent> GetStudentsList();
    IStudent Find(string studentId);
    IStudent Find(string studentId, string password);
    IStudent GetAddNewStudentObject(string studentId);
    bool IsStudentExist(string studentId);
}