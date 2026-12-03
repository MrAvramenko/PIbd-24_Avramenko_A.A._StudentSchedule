namespace StudentSchedule.Entities;

public class TeachingAssignment
{
    public int Id { get; private set; }

    public int TeacherId { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public IEnumerable<TeachingAssignmentItem> Items { get; private set; } = [];

    public static TeachingAssignment CreateOperation(int id, int teacherId, IEnumerable<TeachingAssignmentItem> items)
    {
        return new TeachingAssignment
        {
            Id = id,
            TeacherId = teacherId,
            CreatedAt = DateTime.Now,
            Items = items ?? []
        };
    }
}