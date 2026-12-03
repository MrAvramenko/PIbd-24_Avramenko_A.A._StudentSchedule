using System.ComponentModel;

namespace StudentSchedule.Enums;

public enum LessonType
{
    [Description("Не выбрано")]
    None = 0,

    [Description("Лекция")]
    Lecture = 1,

    [Description("Лабораторная работа")]
    Laboratory = 2
}