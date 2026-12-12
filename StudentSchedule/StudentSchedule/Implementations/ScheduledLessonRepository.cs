using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StudentSchedule.Data;
using StudentSchedule.Entities;
using StudentSchedule.Repositories;

namespace StudentSchedule.Implementations;

internal class ScheduledLessonRepository : IScheduledLessonRepository
{
    private readonly DataContext _context;
    private readonly ILogger<ScheduledLessonRepository> _logger;

    public ScheduledLessonRepository(DataContext context, ILogger<ScheduledLessonRepository> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public IEnumerable<ScheduledLesson> ReadScheduledLessons()
    {
        _logger.LogInformation("Чтение расписания");
        try
        {
            var result = _context.ScheduledLessons
                .AsNoTracking()
                .Include(x => x.StudentGroup)
                .Include(x => x.Classroom)
                .Include(x => x.Teacher)
                .Include(x => x.CurriculumEntry)
                .OrderBy(x => x.LessonDate)
                .ThenBy(x => x.PairNumber)
                .ToList();
            _logger.LogInformation("Прочитано занятий: {Count}", result.Count);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при чтении расписания");
            throw;
        }
    }

    public void CreateScheduledLesson(ScheduledLesson scheduledLesson)
    {
        _logger.LogInformation(
            "Создание занятия: дата {Date}, пара {Pair}, группа {GroupId}, аудитория {ClassroomId}, преподаватель {TeacherId}, дисциплина плана {CurriculumEntryId}, вид {LessonType}",
            scheduledLesson.LessonDate, scheduledLesson.PairNumber, scheduledLesson.StudentGroupId,
            scheduledLesson.ClassroomId, scheduledLesson.TeacherId, scheduledLesson.CurriculumEntryId, scheduledLesson.LessonType);
        try
        {
            _context.ScheduledLessons.Add(scheduledLesson);
            _context.SaveChanges();
            _logger.LogInformation("Занятие создано, Id = {Id}", scheduledLesson.Id);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Ошибка при создании занятия");
            throw DatabaseErrorTranslator.Translate(ex);
        }
        finally
        {
            _context.ChangeTracker.Clear();
        }
    }
}