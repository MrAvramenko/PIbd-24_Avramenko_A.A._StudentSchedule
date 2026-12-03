using StudentSchedule.Enums;

namespace StudentSchedule.Entities;

public class ScheduledLesson
{
    public int Id { get; private set; }

    public int StudentGroupId { get; private set; }

    public int ClassroomId { get; private set; }

    public int TeacherId { get; private set; }

    public int CurriculumEntryId { get; private set; }

    public DateTime LessonDate { get; private set; }

    public int PairNumber { get; private set; }

    public LessonType LessonType { get; private set; }

    public static ScheduledLesson CreateOperation(int id, int studentGroupId, int classroomId, int teacherId, int curriculumEntryId, DateTime lessonDate, int pairNumber, LessonType lessonType)
    {
        return new ScheduledLesson
        {
            Id = id,
            StudentGroupId = studentGroupId,
            ClassroomId = classroomId,
            TeacherId = teacherId,
            CurriculumEntryId = curriculumEntryId,
            LessonDate = lessonDate.Date,
            PairNumber = pairNumber,
            LessonType = lessonType
        };
    }
}