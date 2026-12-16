using Microsoft.Extensions.Logging;
using StudentSchedule.Builders;
using StudentSchedule.Repositories;

namespace StudentSchedule.Documents;

internal class TeacherOperationsReport
{
    private static readonly string[] TableHeader =
        ["Дата", "Операция", "Описание", "Назначено дисциплин", "Проведено занятий"];

    private readonly ITeacherRepository _teacherRepository;
    private readonly ITeachingAssignmentRepository _teachingAssignmentRepository;
    private readonly IScheduledLessonRepository _scheduledLessonRepository;
    private readonly ILogger<TeacherOperationsReport> _logger;

    public TeacherOperationsReport(
        ITeacherRepository teacherRepository,
        ITeachingAssignmentRepository teachingAssignmentRepository,
        IScheduledLessonRepository scheduledLessonRepository,
        ILogger<TeacherOperationsReport> logger)
    {
        _teacherRepository = teacherRepository ?? throw new ArgumentNullException(nameof(teacherRepository));
        _teachingAssignmentRepository = teachingAssignmentRepository ?? throw new ArgumentNullException(nameof(teachingAssignmentRepository));
        _scheduledLessonRepository = scheduledLessonRepository ?? throw new ArgumentNullException(nameof(scheduledLessonRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public bool CreateTable(string filePath, int teacherId, DateTime startDate, DateTime endDate)
    {
        _logger.LogInformation(
            "Формирование отчёта по операциям преподавателя: файл {FilePath}, преподаватель {TeacherId}, период {StartDate:dd.MM.yyyy} - {EndDate:dd.MM.yyyy}",
            filePath, teacherId, startDate, endDate);

        try
        {
            var teacher = _teacherRepository.ReadTeacherById(teacherId)
                ?? throw new InvalidOperationException("Преподаватель не найден.");

            new ExcelBuilder(filePath)
                .AddHeader("Операции преподавателя", 0, TableHeader.Length)
                .AddParagraph($"{teacher.FullName}, за период с {startDate:dd.MM.yyyy} по {endDate:dd.MM.yyyy}", 0)
                .AddTable([10, 18, 40, 12, 12], GetData(teacherId, startDate, endDate), hasTotalRow: true)
                .Build();

            _logger.LogInformation("Отчёт по операциям преподавателя сформирован: {FilePath}", filePath);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при формировании отчёта по операциям преподавателя: {FilePath}", filePath);
            return false;
        }
    }

    private List<string[]> GetData(int teacherId, DateTime startDate, DateTime endDate)
    {
        var from = startDate.Date;
        var to = endDate.Date;

        var records = _teachingAssignmentRepository.ReadTeachingAssignments()
            .Where(x => x.TeacherId == teacherId && x.CreatedAt.Date >= from && x.CreatedAt.Date <= to)
            .Select(x => new
            {
                Date = x.CreatedAt.Date,
                Order = 0,
                Operation = "Назначение дисциплин",
                Description = x.ItemsText,
                Assigned = (int?)x.Items.Count,
                Held = (int?)null
            })
            .Concat(_scheduledLessonRepository.ReadScheduledLessons()
                .Where(x => x.TeacherId == teacherId && x.LessonDate.Date >= from && x.LessonDate.Date <= to)
                .Select(x => new
                {
                    Date = x.LessonDate.Date,
                    Order = x.PairNumber,
                    Operation = "Занятие расписания",
                    Description = $"{x.StudentGroupName}, ауд. {x.ClassroomNumber}, {x.PairNumber} пара, {x.DisciplineName} ({x.LessonTypeName})",
                    Assigned = (int?)null,
                    Held = (int?)1
                }))
            .OrderBy(x => x.Date)
            .ThenBy(x => x.Order)
            .ToList();

        var rows = records.Select(x => new[]
        {
            x.Date.ToString("dd.MM.yyyy"),
            x.Operation,
            x.Description,
            x.Assigned?.ToString() ?? string.Empty,
            x.Held?.ToString() ?? string.Empty
        });

        var total = new[]
        {
            "Итого",
            string.Empty,
            string.Empty,
            records.Sum(x => x.Assigned ?? 0).ToString(),
            records.Sum(x => x.Held ?? 0).ToString()
        };

        return new[] { TableHeader }.Concat(rows).Append(total).ToList();
    }
}