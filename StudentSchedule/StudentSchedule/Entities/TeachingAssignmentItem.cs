using StudentSchedule.Enums;

namespace StudentSchedule.Entities;

public class TeachingAssignmentItem
{
    public int Id { get; private set; }

    public int CurriculumEntryId { get; private set; }

    public LessonKinds AllowedKinds { get; private set; }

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