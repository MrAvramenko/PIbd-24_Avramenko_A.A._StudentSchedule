using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentSchedule.Entities;

public class TeachingAssignment
{
    [Key]
    [Column("id")]
    public int Id { get; private set; }

    [Browsable(false)]
    [Column("teacher_id")]
    [ForeignKey(nameof(Teacher))]
    public int TeacherId { get; private set; }

    [Browsable(false)]
    public Teacher Teacher { get; private set; } = null!;

    [DisplayName("Преподаватель")]
    [NotMapped]
    public string TeacherName => Teacher?.FullName ?? string.Empty;

    [DisplayName("Дата регистрации")]
    [Column("created_at", TypeName = "timestamp without time zone")]
    public DateTime CreatedAt { get; private set; }

    [Browsable(false)]
    public ICollection<TeachingAssignmentItem> Items { get; private set; } = new List<TeachingAssignmentItem>();

    [DisplayName("Дисциплины")]
    [NotMapped]
    public string ItemsText => string.Join("; ", Items.Select(x => $"{x.DisciplineName} ({x.AllowedKindsName})"));

    public static TeachingAssignment CreateOperation(int id, int teacherId, IEnumerable<TeachingAssignmentItem> items)
    {
        return new TeachingAssignment
        {
            Id = id,
            TeacherId = teacherId,
            CreatedAt = DateTime.Now,
            Items = (items ?? []).ToList()
        };
    }
}