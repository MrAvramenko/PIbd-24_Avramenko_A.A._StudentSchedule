using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentSchedule.Entities;

public class Teacher
{
    [Key]
    [Column("id")]
    public int Id { get; private set; }

    [DisplayName("ФИО преподавателя")]
    [Required]
    [MaxLength(200)]
    [Column("full_name")]
    public string FullName { get; private set; } = string.Empty;

    public static Teacher CreateEntity(int id, string fullName)
    {
        return new Teacher
        {
            Id = id,
            FullName = fullName ?? string.Empty
        };
    }
}