using Microsoft.Extensions.Logging;
using StudentSchedule.Builders;
using StudentSchedule.Repositories;

namespace StudentSchedule.Documents;

internal class LessonChartReport
{
    private readonly IScheduledLessonRepository _scheduledLessonRepository;
    private readonly ILogger<LessonChartReport> _logger;

    public LessonChartReport(
        IScheduledLessonRepository scheduledLessonRepository,
        ILogger<LessonChartReport> logger)
    {
        _scheduledLessonRepository = scheduledLessonRepository ?? throw new ArgumentNullException(nameof(scheduledLessonRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public bool CreateChart(string filePath, DateTime date)
    {
        _logger.LogInformation(
            "Формирование диаграммы занятий: файл {FilePath}, дата {Date:dd.MM.yyyy}",
            filePath, date);

        try
        {
            var data = GetData(date);

            var builder = new PdfBuilder(filePath)
                .AddHeader("Распределение занятий по группам")
                .AddParagraph($"Дата: {date:dd.MM.yyyy}");

            if (data.Count == 0)
            {
                builder.AddParagraph("На выбранную дату занятий нет.");
            }
            else
            {
                builder
                    .AddParagraph($"Всего занятий: {data.Sum(x => (int)x.Value)}")
                    .AddPieChart($"Занятия на {date:dd MMMM yyyy}", data);
            }

            builder.Build();
            _logger.LogInformation(
                "Диаграмма занятий сформирована: {FilePath}, групп на диаграмме {Count}",
                filePath, data.Count);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при формировании диаграммы занятий: {FilePath}", filePath);
            return false;
        }
    }

    private List<(string Caption, double Value)> GetData(DateTime date)
    {
        return _scheduledLessonRepository.ReadScheduledLessons()
            .Where(x => x.LessonDate.Date == date.Date)
            .GroupBy(x => x.StudentGroupName)
            .Select(group => (Caption: group.Key, Value: (double)group.Count()))
            .OrderBy(x => x.Caption)
            .ToList();
    }
}