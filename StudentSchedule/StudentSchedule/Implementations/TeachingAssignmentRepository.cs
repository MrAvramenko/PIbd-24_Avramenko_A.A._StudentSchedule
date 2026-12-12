using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StudentSchedule.Data;
using StudentSchedule.Entities;
using StudentSchedule.Repositories;

namespace StudentSchedule.Implementations;

internal class TeachingAssignmentRepository : ITeachingAssignmentRepository
{
    private const string DuplicateMessage = "Одна и та же дисциплина не может быть указана в назначении дважды.";

    private readonly DataContext _context;
    private readonly ILogger<TeachingAssignmentRepository> _logger;

    public TeachingAssignmentRepository(DataContext context, ILogger<TeachingAssignmentRepository> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public IEnumerable<TeachingAssignment> ReadTeachingAssignments()
    {
        _logger.LogInformation("Чтение списка назначений дисциплин");
        try
        {
            var result = _context.TeachingAssignments
                .AsNoTracking()
                .Include(x => x.Teacher)
                .Include(x => x.Items)
                    .ThenInclude(x => x.CurriculumEntry)
                .OrderByDescending(x => x.CreatedAt)
                .ToList();
            _logger.LogInformation("Прочитано назначений: {Count}", result.Count);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при чтении списка назначений");
            throw;
        }
    }

    public void CreateTeachingAssignment(TeachingAssignment teachingAssignment)
    {
        var items = teachingAssignment.Items.ToList();
        _logger.LogInformation("Создание назначения: преподаватель {TeacherId}, дисциплин {Count}",
            teachingAssignment.TeacherId, items.Count);

        using var transaction = _context.Database.BeginTransaction();
        try
        {
            if (items.Count == 0)
            {
                throw new InvalidOperationException("В назначении должна быть хотя бы одна дисциплина.");
            }

            var header = TeachingAssignment.CreateOperation(0, teachingAssignment.TeacherId, []);
            _context.TeachingAssignments.Add(header);
            _context.SaveChanges();

            foreach (var item in items)
            {
                _context.TeachingAssignmentItems.Add(item);
                _context.Entry(item).Property(x => x.TeachingAssignmentId).CurrentValue = header.Id;
                _logger.LogInformation("Добавление строки: дисциплина плана {CurriculumEntryId}, виды занятий {Kinds}",
                    item.CurriculumEntryId, item.AllowedKinds);
            }

            _context.SaveChanges();
            transaction.Commit();
            _logger.LogInformation("Назначение создано, Id = {Id}, строк {Count}", header.Id, items.Count);
        }
        catch (DbUpdateException ex)
        {
            transaction.Rollback();
            _logger.LogError(ex, "Ошибка при создании назначения, транзакция отменена");
            throw DatabaseErrorTranslator.Translate(ex, DuplicateMessage);
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            _logger.LogError(ex, "Ошибка при создании назначения, транзакция отменена");
            throw;
        }
        finally
        {
            _context.ChangeTracker.Clear();
        }
    }
}