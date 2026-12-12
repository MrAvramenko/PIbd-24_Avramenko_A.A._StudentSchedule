using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentSchedule.Entities;

public class CurriculumEntry
{
    [Key]
    [Column("id")]
    public int Id { get; private set; }

    [DisplayName("Курс")]
    [Column("course")]
    public int Course { get; private set; }

    [DisplayName("Дисциплина")]
    [Required]
    [MaxLength(200)]
    [Column("discipline_name")]
    public string DisciplineName { get; private set; } = string.Empty;

    [DisplayName("Количество лекций")]
    [Column("lecture_count")]
    public int LectureCount { get; private set; }

    [DisplayName("Количество лабораторных")]
    [Column("laboratory_count")]
    public int LaboratoryCount { get; private set; }

    [Browsable(false)]
    [NotMapped]
    public string FullName => $"{Course} курс — {DisciplineName}";

    public override string ToString() => FullName;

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