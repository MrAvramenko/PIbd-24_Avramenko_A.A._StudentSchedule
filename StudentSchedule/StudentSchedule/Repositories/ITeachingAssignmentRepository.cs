using StudentSchedule.Entities;

namespace StudentSchedule.Repositories;

public interface ITeachingAssignmentRepository
{
    IEnumerable<TeachingAssignment> ReadTeachingAssignments();

    void CreateTeachingAssignment(TeachingAssignment teachingAssignment);
}