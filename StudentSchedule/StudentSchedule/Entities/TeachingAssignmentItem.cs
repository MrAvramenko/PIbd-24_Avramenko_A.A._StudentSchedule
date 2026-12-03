using StudentSchedule.Enums;

namespace StudentSchedule.Entities;

public class TeachingAssignmentItem
{
    public int Id { get; private set; }

    public int CurriculumEntryId { get; private set; }

    public LessonKinds AllowedKinds { get; private set; }

    public string DisciplineName { get; private set; } = string.Empty;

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