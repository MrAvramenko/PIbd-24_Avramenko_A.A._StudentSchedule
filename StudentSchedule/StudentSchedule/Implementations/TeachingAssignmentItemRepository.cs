using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StudentSchedule.Data;
using StudentSchedule.Entities;
using StudentSchedule.Repositories;

namespace StudentSchedule.Implementations;

internal class TeachingAssignmentItemRepository : ITeachingAssignmentItemRepository
{
    private const string DuplicateMessage = "Эта дисциплина уже есть в назначении.";

    private readonly DataContext _context;
    private readonly ILogger<TeachingAssignmentItemRepository> _logger;

    public TeachingAssignmentItemRepository(DataContext context, ILogger<TeachingAssignmentItemRepository> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public IEnumerable<TeachingAssignmentItem> ReadTeachingAssignmentItems(int? teachingAssignmentId = null)
    {
        _logger.LogInformation("Чтение строк назначений, назначение: {TeachingAssignmentId}", teachingAssignmentId);
        try
        {
            var query = _context.TeachingAssignmentItems
                .AsNoTracking()
                .Include(x => x.CurriculumEntry)
                .AsQueryable();

            if (teachingAssignmentId.HasValue)
            {
                query = query.Where(x => x.TeachingAssignmentId == teachingAssignmentId.Value);
            }

            var result = query.OrderBy(x => x.Id).ToList();
            _logger.LogInformation("Прочитано строк назначений: {Count}", result.Count);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при чтении строк назначений");
            throw;
        }
    }

    public void CreateTeachingAssignmentItem(int teachingAssignmentId, TeachingAssignmentItem teachingAssignmentItem)
    {
        _logger.LogInformation("Добавление строки в назначение {TeachingAssignmentId}: дисциплина плана {CurriculumEntryId}, виды занятий {Kinds}",
            teachingAssignmentId, teachingAssignmentItem.CurriculumEntryId, teachingAssignmentItem.AllowedKinds);
        try
        {
            if (!_context.TeachingAssignments.AsNoTracking().Any(x => x.Id == teachingAssignmentId))
            {
                throw new InvalidOperationException("Назначение не найдено.");
            }

            _context.TeachingAssignmentItems.Add(teachingAssignmentItem);
            _context.Entry(teachingAssignmentItem).Property(x => x.TeachingAssignmentId).CurrentValue = teachingAssignmentId;
            _context.SaveChanges();
            _logger.LogInformation("Строка добавлена, Id = {Id}", teachingAssignmentItem.Id);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Ошибка при добавлении строки в назначение {TeachingAssignmentId}", teachingAssignmentId);
            throw DatabaseErrorTranslator.Translate(ex, DuplicateMessage);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при добавлении строки в назначение {TeachingAssignmentId}", teachingAssignmentId);
            throw;
        }
        finally
        {
            _context.ChangeTracker.Clear();
        }
    }
}