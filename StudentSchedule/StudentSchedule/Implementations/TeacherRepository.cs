using StudentSchedule.Entities;
using StudentSchedule.Repositories;

namespace StudentSchedule.Implementations;

internal class TeacherRepository : ITeacherRepository
{
    public void CreateTeacher(Teacher teacher)
    {
    }

    public void DeleteTeacher(int id)
    {
    }

    public Teacher? ReadTeacherById(int id)
    {
        return null;
    }

    public IEnumerable<Teacher> ReadTeachers()
    {
        return [];
    }

    public void UpdateTeacher(Teacher teacher)
    {
    }
}