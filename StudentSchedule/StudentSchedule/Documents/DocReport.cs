using Microsoft.Extensions.Logging;
using StudentSchedule.Builders;
using StudentSchedule.Repositories;

namespace StudentSchedule.Documents;

internal class DocReport
{
    private readonly IClassroomRepository _classroomRepository;
    private readonly IStudentGroupRepository _studentGroupRepository;
    private readonly ITeacherRepository _teacherRepository;
    private readonly ICurriculumEntryRepository _curriculumEntryRepository;
    private readonly ILogger<DocReport> _logger;

    public DocReport(
        IClassroomRepository classroomRepository,
        IStudentGroupRepository studentGroupRepository,
        ITeacherRepository teacherRepository,
        ICurriculumEntryRepository curriculumEntryRepository,
        ILogger<DocReport> logger)
    {
        _classroomRepository = classroomRepository ?? throw new ArgumentNullException(nameof(classroomRepository));
        _studentGroupRepository = studentGroupRepository ?? throw new ArgumentNullException(nameof(studentGroupRepository));
        _teacherRepository = teacherRepository ?? throw new ArgumentNullException(nameof(teacherRepository));
        _curriculumEntryRepository = curriculumEntryRepository ?? throw new ArgumentNullException(nameof(curriculumEntryRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public bool CreateDoc(
        string filePath,
        bool includeClassrooms,
        bool includeStudentGroups,
        bool includeTeachers,
        bool includeCurriculumEntries)
    {
        _logger.LogInformation(
            "Формирование отчёта по справочникам: файл {FilePath}, аудитории {Classrooms}, группы {Groups}, преподаватели {Teachers}, учебный план {Curriculum}",
            filePath, includeClassrooms, includeStudentGroups, includeTeachers, includeCurriculumEntries);

        try
        {
            var builder = new WordBuilder(filePath).AddHeader("Выгрузка справочников");

            if (includeClassrooms)
            {
                AddDirectory(builder, "Аудитории", [3200, 3200, 3200], GetClassrooms());
            }

            if (includeStudentGroups)
            {
                AddDirectory(builder, "Группы студентов", [3200, 3200, 3200], GetStudentGroups());
            }

            if (includeTeachers)
            {
                AddDirectory(builder, "Преподаватели", [1500, 8100], GetTeachers());
            }

            if (includeCurriculumEntries)
            {
                AddDirectory(builder, "Учебный план", [1200, 4800, 1800, 1800], GetCurriculumEntries());
            }

            builder.Build();
            _logger.LogInformation("Отчёт по справочникам сформирован: {FilePath}", filePath);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при формировании отчёта по справочникам: {FilePath}", filePath);
            return false;
        }
    }

    private static void AddDirectory(WordBuilder builder, string title, int[] widths, List<string[]> data)
    {
        builder.AddHeader(title);
        if (data.Count > 1)
        {
            builder.AddTable(widths, data);
        }
        else
        {
            builder.AddParagraph("Записей нет.");
        }
    }

    private List<string[]> GetClassrooms()
    {
        return WithHeader(
            ["Номер аудитории", "Количество мест", "Тип аудитории"],
            _classroomRepository.ReadClassrooms()
                .Select(x => new[] { x.Number, x.Capacity.ToString(), x.RoomTypeName }));
    }

    private List<string[]> GetStudentGroups()
    {
        return WithHeader(
            ["Название группы", "Количество студентов", "Курс"],
            _studentGroupRepository.ReadStudentGroups()
                .Select(x => new[] { x.Name, x.Size.ToString(), x.Course.ToString() }));
    }

    private List<string[]> GetTeachers()
    {
        return WithHeader(
            ["№ п/п", "ФИО преподавателя"],
            _teacherRepository.ReadTeachers()
                .Select((x, i) => new[] { (i + 1).ToString(), x.FullName }));
    }

    private List<string[]> GetCurriculumEntries()
    {
        return WithHeader(
            ["Курс", "Дисциплина", "Лекций", "Лабораторных"],
            _curriculumEntryRepository.ReadCurriculumEntries()
                .Select(x => new[] { x.Course.ToString(), x.DisciplineName, x.LectureCount.ToString(), x.LaboratoryCount.ToString() }));
    }

    private static List<string[]> WithHeader(string[] header, IEnumerable<string[]> rows)
    {
        return new[] { header }.Concat(rows).ToList();
    }
}