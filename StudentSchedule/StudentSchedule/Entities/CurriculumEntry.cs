using System.ComponentModel;

namespace StudentSchedule.Entities;

public class CurriculumEntry
{
    public int Id { get; private set; }

    [DisplayName("Курс")]
    public int Course { get; private set; }

    [DisplayName("Дисциплина")]
    public string DisciplineName { get; private set; } = string.Empty;

    [DisplayName("Количество лекций")]
    public int LectureCount { get; private set; }

    [DisplayName("Количество лабораторных")]
    public int LaboratoryCount { get; private set; }

    [Browsable(false)]
    public string FullName => $"{Course} курс — {DisciplineName}";

    public static CurriculumEntry CreateOperation(int id, int course, string disciplineName, int lectureCount, int laboratoryCount)
    {
        return new CurriculumEntry
        {
            Id = id,
            Course = course,
            DisciplineName = disciplineName ?? string.Empty,
            LectureCount = lectureCount,
            LaboratoryCount = laboratoryCount
        };
    }
}