using StudentSchedule.Entities;

namespace StudentSchedule.Repositories;

public interface IStudentGroupRepository
{
    IEnumerable<StudentGroup> ReadStudentGroups();

    StudentGroup? ReadStudentGroupById(int id);

    void CreateStudentGroup(StudentGroup studentGroup);

    void UpdateStudentGroup(StudentGroup studentGroup);

    void DeleteStudentGroup(int id);
}