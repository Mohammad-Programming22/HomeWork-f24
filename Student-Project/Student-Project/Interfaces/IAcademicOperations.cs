public interface IAcademicOperations
{
    void AddGradePoints(float points);
    bool SubtractGradePoints(float points);
    void TransferGradePoints(float points, IStudent destinationStudent, string teacherName);
    double CalculateGPA();
}