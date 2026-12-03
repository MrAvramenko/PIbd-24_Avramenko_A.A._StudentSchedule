namespace StudentSchedule.Entities;

public class CurriculumEntry
{
    public int Id { get; private set; }

    public int Course { get; private set; }

    public string DisciplineName { get; private set; } = string.Empty;

    public int LectureCount { get; private set; }

    public int LaboratoryCount { get; private set; }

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