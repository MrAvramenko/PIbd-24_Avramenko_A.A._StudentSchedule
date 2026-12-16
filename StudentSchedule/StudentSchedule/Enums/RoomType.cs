using System.ComponentModel;

namespace StudentSchedule.Enums;

public enum RoomType
{
    [Description("Не выбрано")]
    None = 0,

    [Description("Лекционная аудитория")]
    LectureHall = 1,

    [Description("Компьютерный класс")]
    ComputerClass = 2
}