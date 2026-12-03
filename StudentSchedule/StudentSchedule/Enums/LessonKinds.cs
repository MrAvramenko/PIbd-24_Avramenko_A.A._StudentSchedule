using System.ComponentModel;

namespace StudentSchedule.Enums;

[Flags]
public enum LessonKinds
{
    [Description("Не выбрано")]
    None = 0,

    [Description("Лекции")]
    Lecture = 1,

    [Description("Лабораторные")]
    Laboratory = 2
}