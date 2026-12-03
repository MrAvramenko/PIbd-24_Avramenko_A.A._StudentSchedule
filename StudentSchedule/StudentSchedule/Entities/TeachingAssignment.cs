using System.ComponentModel;

namespace StudentSchedule.Entities;

public class TeachingAssignment
{
    public int Id { get; private set; }

    [Browsable(false)]
    public int TeacherId { get; private set; }

    [DisplayName("Преподаватель")]
    public string TeacherName { get; private set; } = string.Empty;

    [DisplayName("Дата регистрации")]
    public DateTime CreatedAt { get; private set; }

    [Browsable(false)]
    public IEnumerable<TeachingAssignmentItem> Items { get; private set; } = [];

    [DisplayName("Дисциплины")]
    public string ItemsText => string.Join("; ", Items.Select(x => $"{x.DisciplineName} ({x.AllowedKindsName})"));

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