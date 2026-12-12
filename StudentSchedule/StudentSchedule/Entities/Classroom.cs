using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using StudentSchedule.Enums;

namespace StudentSchedule.Entities;

[Index(nameof(Number), IsUnique = true)]
public class Classroom
{
    [Key]
    [Column("id")]
    public int Id { get; private set; }

    [DisplayName("Номер аудитории")]
    [Required]
    [MaxLength(50)]
    [Column("number")]
    public string Number { get; private set; } = string.Empty;

    [DisplayName("Количество мест")]
    [Column("capacity")]
    public int Capacity { get; private set; }

    [Browsable(false)]
    [Column("room_type")]
    public RoomType RoomType { get; private set; }

    [DisplayName("Тип аудитории")]
    [NotMapped]
    public string RoomTypeName => RoomType.GetDescription();

    public static Classroom CreateEntity(int id, string number, int capacity, RoomType roomType)
    {
        return new Classroom
        {
            Id = id,
            Number = number ?? string.Empty,
            Capacity = capacity,
            RoomType = roomType
        };
    }
}