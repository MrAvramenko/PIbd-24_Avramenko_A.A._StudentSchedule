using StudentSchedule.Entities;
using StudentSchedule.Repositories;

namespace StudentSchedule.Implementations;

internal class TeachingAssignmentRepository : ITeachingAssignmentRepository
{
    public void CreateTeachingAssignment(TeachingAssignment teachingAssignment)
    {
    }

    public IEnumerable<TeachingAssignment> ReadTeachingAssignments()
    {
        return [];
    }
}