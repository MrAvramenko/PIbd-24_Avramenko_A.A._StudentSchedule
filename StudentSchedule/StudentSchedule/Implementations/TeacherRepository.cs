using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StudentSchedule.Data;
using StudentSchedule.Entities;
using StudentSchedule.Repositories;

namespace StudentSchedule.Implementations;

internal class TeacherRepository : ITeacherRepository
{
    private readonly DataContext _context;
    private readonly ILogger<TeacherRepository> _logger;

    public TeacherRepository(DataContext context, ILogger<TeacherRepository> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public IEnumerable<Teacher> ReadTeachers()
    {
        _logger.LogInformation("Чтение списка преподавателей");
        try
        {
            var result = _context.Teachers.AsNoTracking().OrderBy(x => x.FullName).ToList();
            _logger.LogInformation("Прочитано преподавателей: {Count}", result.Count);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при чтении списка преподавателей");
            throw;
        }
    }

    public Teacher? ReadTeacherById(int id)
    {
        _logger.LogInformation("Чтение преподавателя по идентификатору {Id}", id);
        try
        {
            var result = _context.Teachers.AsNoTracking().FirstOrDefault(x => x.Id == id);
            _logger.LogInformation("Преподаватель {Id} {Result}", id, result is null ? "не найден" : "найден");
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при чтении преподавателя {Id}", id);
            throw;
        }
    }

    public void CreateTeacher(Teacher teacher)
    {
        _logger.LogInformation("Создание преподавателя: {FullName}", teacher.FullName);
        try
        {
            _context.Teachers.Add(teacher);
            _context.SaveChanges();
            _logger.LogInformation("Преподаватель создан, Id = {Id}", teacher.Id);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Ошибка при создании преподавателя {FullName}", teacher.FullName);
            throw DatabaseErrorTranslator.Translate(ex);
        }
        finally
        {
            _context.ChangeTracker.Clear();
        }
    }

    public void UpdateTeacher(Teacher teacher)
    {
        _logger.LogInformation("Изменение преподавателя {Id}: {FullName}", teacher.Id, teacher.FullName);
        try
        {
            if (!_context.Teachers.AsNoTracking().Any(x => x.Id == teacher.Id))
            {
                throw new InvalidOperationException("Преподаватель не найден.");
            }

            _context.Teachers.Update(teacher);
            _context.SaveChanges();
            _logger.LogInformation("Преподаватель {Id} изменён", teacher.Id);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Ошибка при изменении преподавателя {Id}", teacher.Id);
            throw DatabaseErrorTranslator.Translate(ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при изменении преподавателя {Id}", teacher.Id);
            throw;
        }
        finally
        {
            _context.ChangeTracker.Clear();
        }
    }

    public void DeleteTeacher(int id)
    {
        _logger.LogInformation("Удаление преподавателя {Id}", id);
        try
        {
            var teacher = _context.Teachers.FirstOrDefault(x => x.Id == id)
                ?? throw new InvalidOperationException("Преподаватель не найден.");

            _context.Teachers.Remove(teacher);
            _context.SaveChanges();
            _logger.LogInformation("Преподаватель {Id} удалён", id);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Ошибка при удалении преподавателя {Id}", id);
            throw DatabaseErrorTranslator.Translate(ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при удалении преподавателя {Id}", id);
            throw;
        }
        finally
        {
            _context.ChangeTracker.Clear();
        }
    }
}