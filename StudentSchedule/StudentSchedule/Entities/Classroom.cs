using System.ComponentModel;
using StudentSchedule.Enums;

namespace StudentSchedule.Entities;

public class Classroom
{
    public int Id { get; private set; }

    [DisplayName("Номер аудитории")]
    public string Number { get; private set; } = string.Empty;

    [DisplayName("Количество мест")]
    public int Capacity { get; private set; }

    [Browsable(false)]
    public RoomType RoomType { get; private set; }

    [DisplayName("Тип аудитории")]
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