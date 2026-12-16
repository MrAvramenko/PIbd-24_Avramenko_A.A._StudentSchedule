using StudentSchedule.Entities;

namespace StudentSchedule.Repositories;

public interface IClassroomRepository
{
    IEnumerable<Classroom> ReadClassrooms();

    Classroom? ReadClassroomById(int id);

    void CreateClassroom(Classroom classroom);

    void UpdateClassroom(Classroom classroom);

    void DeleteClassroom(int id);
}