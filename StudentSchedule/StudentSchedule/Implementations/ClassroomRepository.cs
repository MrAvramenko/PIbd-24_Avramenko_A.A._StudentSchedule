using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StudentSchedule.Data;
using StudentSchedule.Entities;
using StudentSchedule.Repositories;

namespace StudentSchedule.Implementations;

internal class ClassroomRepository : IClassroomRepository
{
    private const string DuplicateMessage = "Аудитория с таким номером уже существует.";

    private readonly DataContext _context;
    private readonly ILogger<ClassroomRepository> _logger;

    public ClassroomRepository(DataContext context, ILogger<ClassroomRepository> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public IEnumerable<Classroom> ReadClassrooms()
    {
        _logger.LogInformation("Чтение списка аудиторий");
        try
        {
            var result = _context.Classrooms.AsNoTracking().OrderBy(x => x.Number).ToList();
            _logger.LogInformation("Прочитано аудиторий: {Count}", result.Count);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при чтении списка аудиторий");
            throw;
        }
    }

    public Classroom? ReadClassroomById(int id)
    {
        _logger.LogInformation("Чтение аудитории по идентификатору {Id}", id);
        try
        {
            var result = _context.Classrooms.AsNoTracking().FirstOrDefault(x => x.Id == id);
            _logger.LogInformation("Аудитория {Id} {Result}", id, result is null ? "не найдена" : "найдена");
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при чтении аудитории {Id}", id);
            throw;
        }
    }

    public void CreateClassroom(Classroom classroom)
    {
        _logger.LogInformation("Создание аудитории: {Number}, мест {Capacity}, тип {RoomType}",
            classroom.Number, classroom.Capacity, classroom.RoomType);
        try
        {
            _context.Classrooms.Add(classroom);
            _context.SaveChanges();
            _logger.LogInformation("Аудитория создана, Id = {Id}", classroom.Id);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Ошибка при создании аудитории {Number}", classroom.Number);
            throw DatabaseErrorTranslator.Translate(ex, DuplicateMessage);
        }
        finally
        {
            _context.ChangeTracker.Clear();
        }
    }

    public void UpdateClassroom(Classroom classroom)
    {
        _logger.LogInformation("Изменение аудитории {Id}: {Number}, мест {Capacity}, тип {RoomType}",
            classroom.Id, classroom.Number, classroom.Capacity, classroom.RoomType);
        try
        {
            if (!_context.Classrooms.AsNoTracking().Any(x => x.Id == classroom.Id))
            {
                throw new InvalidOperationException("Аудитория не найдена.");
            }

            _context.Classrooms.Update(classroom);
            _context.SaveChanges();
            _logger.LogInformation("Аудитория {Id} изменена", classroom.Id);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Ошибка при изменении аудитории {Id}", classroom.Id);
            throw DatabaseErrorTranslator.Translate(ex, DuplicateMessage);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при изменении аудитории {Id}", classroom.Id);
            throw;
        }
        finally
        {
            _context.ChangeTracker.Clear();
        }
    }

    public void DeleteClassroom(int id)
    {
        _logger.LogInformation("Удаление аудитории {Id}", id);
        try
        {
            var classroom = _context.Classrooms.FirstOrDefault(x => x.Id == id)
                ?? throw new InvalidOperationException("Аудитория не найдена.");

            _context.Classrooms.Remove(classroom);
            _context.SaveChanges();
            _logger.LogInformation("Аудитория {Id} удалена", id);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Ошибка при удалении аудитории {Id}", id);
            throw DatabaseErrorTranslator.Translate(ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при удалении аудитории {Id}", id);
            throw;
        }
        finally
        {
            _context.ChangeTracker.Clear();
        }
    }
}