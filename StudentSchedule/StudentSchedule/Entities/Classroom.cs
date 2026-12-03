using StudentSchedule.Enums;

namespace StudentSchedule.Entities;

public class Classroom
{
    public int Id { get; private set; }

    public string Number { get; private set; } = string.Empty;

    public int Capacity { get; private set; }

    public RoomType RoomType { get; private set; }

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