using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using StudentSchedule.Enums;

namespace StudentSchedule.Entities;

public class TeachingAssignmentItem
{
    [Key]
    [Column("id")]
    public int Id { get; private set; }

    [Column("teaching_assignment_id")]
    [ForeignKey(nameof(TeachingAssignment))]
    public int TeachingAssignmentId { get; private set; }

    public TeachingAssignment TeachingAssignment { get; private set; } = null!;

    [Column("curriculum_entry_id")]
    [ForeignKey(nameof(CurriculumEntry))]
    public int CurriculumEntryId { get; private set; }

    public CurriculumEntry CurriculumEntry { get; private set; } = null!;

    [Column("allowed_kinds")]
    public LessonKinds AllowedKinds { get; private set; }

    [NotMapped]
    public string DisciplineName => CurriculumEntry?.DisciplineName ?? string.Empty;

    [NotMapped]
    public string AllowedKindsName => string.Join(", ",
        new[] { LessonKinds.Lecture, LessonKinds.Laboratory }.Where(kind => AllowedKinds.HasFlag(kind)).Select(kind => kind.GetDescription()));

    public static TeachingAssignmentItem CreateElement(int id, int curriculumEntryId, LessonKinds allowedKinds)
    {
        return new TeachingAssignmentItem
        {
            Id = id,
            CurriculumEntryId = curriculumEntryId,
            AllowedKinds = allowedKinds
        };
    }
}