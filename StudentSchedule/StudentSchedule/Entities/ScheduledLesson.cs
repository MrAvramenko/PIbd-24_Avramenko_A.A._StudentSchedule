using System.ComponentModel;
using StudentSchedule.Enums;

namespace StudentSchedule.Entities;

public class ScheduledLesson
{
    public int Id { get; private set; }

    [Browsable(false)]
    public int StudentGroupId { get; private set; }

    [Browsable(false)]
    public int ClassroomId { get; private set; }

    [Browsable(false)]
    public int TeacherId { get; private set; }

    [Browsable(false)]
    public int CurriculumEntryId { get; private set; }

    [DisplayName("Дата")]
    public DateTime LessonDate { get; private set; }

    [DisplayName("Номер пары")]
    public int PairNumber { get; private set; }

    [DisplayName("Группа")]
    public string StudentGroupName { get; private set; } = string.Empty;

    [DisplayName("Аудитория")]
    public string ClassroomNumber { get; private set; } = string.Empty;

    [DisplayName("Преподаватель")]
    public string TeacherName { get; private set; } = string.Empty;

    [DisplayName("Дисциплина")]
    public string DisciplineName { get; private set; } = string.Empty;

    [Browsable(false)]
    public LessonType LessonType { get; private set; }

    [DisplayName("Вид занятия")]
    public string LessonTypeName => LessonType.GetDescription();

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