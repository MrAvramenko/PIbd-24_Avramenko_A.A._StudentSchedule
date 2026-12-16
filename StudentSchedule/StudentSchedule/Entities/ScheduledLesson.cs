using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using StudentSchedule.Enums;

namespace StudentSchedule.Entities;

public class ScheduledLesson
{
    [Key]
    [Column("id")]
    public int Id { get; private set; }

    [Browsable(false)]
    [Column("student_group_id")]
    [ForeignKey(nameof(StudentGroup))]
    public int StudentGroupId { get; private set; }

    [Browsable(false)]
    public StudentGroup StudentGroup { get; private set; } = null!;

    [Browsable(false)]
    [Column("classroom_id")]
    [ForeignKey(nameof(Classroom))]
    public int ClassroomId { get; private set; }

    [Browsable(false)]
    public Classroom Classroom { get; private set; } = null!;

    [Browsable(false)]
    [Column("teacher_id")]
    [ForeignKey(nameof(Teacher))]
    public int TeacherId { get; private set; }

    [Browsable(false)]
    public Teacher Teacher { get; private set; } = null!;

    [Browsable(false)]
    [Column("curriculum_entry_id")]
    [ForeignKey(nameof(CurriculumEntry))]
    public int CurriculumEntryId { get; private set; }

    [Browsable(false)]
    public CurriculumEntry CurriculumEntry { get; private set; } = null!;

    [DisplayName("Дата")]
    [Column("lesson_date", TypeName = "date")]
    public DateTime LessonDate { get; private set; }

    [DisplayName("Номер пары")]
    [Column("pair_number")]
    public int PairNumber { get; private set; }

    [DisplayName("Группа")]
    [NotMapped]
    public string StudentGroupName => StudentGroup?.Name ?? string.Empty;

    [DisplayName("Аудитория")]
    [NotMapped]
    public string ClassroomNumber => Classroom?.Number ?? string.Empty;

    [DisplayName("Преподаватель")]
    [NotMapped]
    public string TeacherName => Teacher?.FullName ?? string.Empty;

    [DisplayName("Дисциплина")]
    [NotMapped]
    public string DisciplineName => CurriculumEntry?.DisciplineName ?? string.Empty;

    [Browsable(false)]
    [Column("lesson_type")]
    public LessonType LessonType { get; private set; }

    [DisplayName("Вид занятия")]
    [NotMapped]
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