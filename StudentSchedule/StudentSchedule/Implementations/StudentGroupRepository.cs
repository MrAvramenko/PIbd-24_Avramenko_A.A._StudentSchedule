using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StudentSchedule.Data;
using StudentSchedule.Entities;
using StudentSchedule.Repositories;

namespace StudentSchedule.Implementations;

internal class StudentGroupRepository : IStudentGroupRepository
{
    private readonly DataContext _context;
    private readonly ILogger<StudentGroupRepository> _logger;

    public StudentGroupRepository(DataContext context, ILogger<StudentGroupRepository> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public IEnumerable<StudentGroup> ReadStudentGroups()
    {
        _logger.LogInformation("Чтение списка групп");
        try
        {
            var result = _context.StudentGroups.AsNoTracking().OrderBy(x => x.Name).ToList();
            _logger.LogInformation("Прочитано групп: {Count}", result.Count);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при чтении списка групп");
            throw;
        }
    }

    public StudentGroup? ReadStudentGroupById(int id)
    {
        _logger.LogInformation("Чтение группы по идентификатору {Id}", id);
        try
        {
            var result = _context.StudentGroups.AsNoTracking().FirstOrDefault(x => x.Id == id);
            _logger.LogInformation("Группа {Id} {Result}", id, result is null ? "не найдена" : "найдена");
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при чтении группы {Id}", id);
            throw;
        }
    }

    public void CreateStudentGroup(StudentGroup studentGroup)
    {
        _logger.LogInformation("Создание группы: {Name}, студентов {Size}, курс {Course}",
            studentGroup.Name, studentGroup.Size, studentGroup.Course);
        try
        {
            _context.StudentGroups.Add(studentGroup);
            _context.SaveChanges();
            _logger.LogInformation("Группа создана, Id = {Id}", studentGroup.Id);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Ошибка при создании группы {Name}", studentGroup.Name);
            throw DatabaseErrorTranslator.Translate(ex);
        }
        finally
        {
            _context.ChangeTracker.Clear();
        }
    }

    public void UpdateStudentGroup(StudentGroup studentGroup)
    {
        _logger.LogInformation("Изменение группы {Id}: {Name}, студентов {Size}, курс {Course}",
            studentGroup.Id, studentGroup.Name, studentGroup.Size, studentGroup.Course);
        try
        {
            if (!_context.StudentGroups.AsNoTracking().Any(x => x.Id == studentGroup.Id))
            {
                throw new InvalidOperationException("Группа не найдена.");
            }

            _context.StudentGroups.Update(studentGroup);
            _context.SaveChanges();
            _logger.LogInformation("Группа {Id} изменена", studentGroup.Id);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Ошибка при изменении группы {Id}", studentGroup.Id);
            throw DatabaseErrorTranslator.Translate(ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при изменении группы {Id}", studentGroup.Id);
            throw;
        }
        finally
        {
            _context.ChangeTracker.Clear();
        }
    }

    public void DeleteStudentGroup(int id)
    {
        _logger.LogInformation("Удаление группы {Id}", id);
        try
        {
            var group = _context.StudentGroups.FirstOrDefault(x => x.Id == id)
                ?? throw new InvalidOperationException("Группа не найдена.");

            _context.StudentGroups.Remove(group);
            _context.SaveChanges();
            _logger.LogInformation("Группа {Id} удалена", id);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Ошибка при удалении группы {Id}", id);
            throw DatabaseErrorTranslator.Translate(ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при удалении группы {Id}", id);
            throw;
        }
        finally
        {
            _context.ChangeTracker.Clear();
        }
    }
}