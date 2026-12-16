using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentSchedule.Entities;

public class StudentGroup
{
    [Key]
    [Column("id")]
    public int Id { get; private set; }

    [DisplayName("Название группы")]
    [Required]
    [MaxLength(100)]
    [Column("name")]
    public string Name { get; private set; } = string.Empty;

    [DisplayName("Количество студентов")]
    [Column("size")]
    public int Size { get; private set; }

    [DisplayName("Курс")]
    [Column("course")]
    public int Course { get; private set; }

    public static StudentGroup CreateEntity(int id, string name, int size, int course)
    {
        return new StudentGroup
        {
            Id = id,
            Name = name ?? string.Empty,
            Size = size,
            Course = course
        };
    }
}