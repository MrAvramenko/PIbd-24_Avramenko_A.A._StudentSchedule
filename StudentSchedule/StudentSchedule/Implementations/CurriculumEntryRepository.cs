using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StudentSchedule.Data;
using StudentSchedule.Entities;
using StudentSchedule.Repositories;

namespace StudentSchedule.Implementations;

internal class CurriculumEntryRepository : ICurriculumEntryRepository
{
    private readonly DataContext _context;
    private readonly ILogger<CurriculumEntryRepository> _logger;

    public CurriculumEntryRepository(DataContext context, ILogger<CurriculumEntryRepository> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public IEnumerable<CurriculumEntry> ReadCurriculumEntries()
    {
        _logger.LogInformation("Чтение учебного плана");
        try
        {
            var result = _context.CurriculumEntries.AsNoTracking()
                .OrderBy(x => x.Course).ThenBy(x => x.DisciplineName).ToList();
            _logger.LogInformation("Прочитано записей учебного плана: {Count}", result.Count);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при чтении учебного плана");
            throw;
        }
    }

    public void CreateCurriculumEntry(CurriculumEntry curriculumEntry)
    {
        _logger.LogInformation("Создание записи учебного плана: курс {Course}, {DisciplineName}, лекций {Lectures}, лабораторных {Labs}",
            curriculumEntry.Course, curriculumEntry.DisciplineName, curriculumEntry.LectureCount, curriculumEntry.LaboratoryCount);
        try
        {
            _context.CurriculumEntries.Add(curriculumEntry);
            _context.SaveChanges();
            _logger.LogInformation("Запись учебного плана создана, Id = {Id}", curriculumEntry.Id);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Ошибка при создании записи учебного плана {DisciplineName}", curriculumEntry.DisciplineName);
            throw DatabaseErrorTranslator.Translate(ex);
        }
        finally
        {
            _context.ChangeTracker.Clear();
        }
    }
}