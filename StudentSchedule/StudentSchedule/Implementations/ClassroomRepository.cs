using StudentSchedule.Entities;
using StudentSchedule.Repositories;

namespace StudentSchedule.Implementations;

internal class ClassroomRepository : IClassroomRepository
{
    public void CreateClassroom(Classroom classroom)
    {
    }

    public void DeleteClassroom(int id)
    {
    }

    public Classroom? ReadClassroomById(int id)
    {
        return null;
    }

    public IEnumerable<Classroom> ReadClassrooms()
    {
        return [];
    }

    public void UpdateClassroom(Classroom classroom)
    {
    }
}