using StudentSchedule.Entities;
using StudentSchedule.Repositories;

namespace StudentSchedule.Implementations;

internal class StudentGroupRepository : IStudentGroupRepository
{
    public void CreateStudentGroup(StudentGroup studentGroup)
    {
    }

    public void DeleteStudentGroup(int id)
    {
    }

    public StudentGroup? ReadStudentGroupById(int id)
    {
        return null;
    }

    public IEnumerable<StudentGroup> ReadStudentGroups()
    {
        return [];
    }

    public void UpdateStudentGroup(StudentGroup studentGroup)
    {
    }
}