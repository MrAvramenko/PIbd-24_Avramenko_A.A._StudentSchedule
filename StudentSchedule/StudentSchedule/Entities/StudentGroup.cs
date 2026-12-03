using System.ComponentModel;

namespace StudentSchedule.Entities;

public class StudentGroup
{
    public int Id { get; private set; }

    [DisplayName("Название группы")]
    public string Name { get; private set; } = string.Empty;

    [DisplayName("Количество студентов")]
    public int Size { get; private set; }

    [DisplayName("Курс")]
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