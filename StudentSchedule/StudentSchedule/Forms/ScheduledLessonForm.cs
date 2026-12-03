using StudentSchedule.Entities;
using StudentSchedule.Enums;
using StudentSchedule.Repositories;

namespace StudentSchedule.Forms;

public partial class ScheduledLessonForm : Form
{
    private readonly IScheduledLessonRepository _scheduledLessonRepository;

    public ScheduledLessonForm(
        IScheduledLessonRepository scheduledLessonRepository,
        IStudentGroupRepository studentGroupRepository,
        IClassroomRepository classroomRepository,
        ITeacherRepository teacherRepository,
        ICurriculumEntryRepository curriculumEntryRepository)
    {
        InitializeComponent();
        _scheduledLessonRepository = scheduledLessonRepository ?? throw new ArgumentNullException(nameof(scheduledLessonRepository));

        BindLookup(comboBoxStudentGroup, "Name", (studentGroupRepository ?? throw new ArgumentNullException(nameof(studentGroupRepository))).ReadStudentGroups());
        BindLookup(comboBoxClassroom, "Number", (classroomRepository ?? throw new ArgumentNullException(nameof(classroomRepository))).ReadClassrooms());
        BindLookup(comboBoxTeacher, "FullName", (teacherRepository ?? throw new ArgumentNullException(nameof(teacherRepository))).ReadTeachers());
        BindLookup(comboBoxCurriculumEntry, "FullName", (curriculumEntryRepository ?? throw new ArgumentNullException(nameof(curriculumEntryRepository))).ReadCurriculumEntries());

        comboBoxLessonType.DisplayMember = "Name";
        comboBoxLessonType.ValueMember = "Value";
        comboBoxLessonType.DataSource = Enum.GetValues<LessonType>()
            .Select(x => new { Value = x, Name = x.GetDescription() })
            .ToList();
    }

    private static void BindLookup<T>(ComboBox comboBox, string displayMember, IEnumerable<T> items)
    {
        comboBox.DisplayMember = displayMember;
        comboBox.ValueMember = "Id";
        comboBox.DataSource = items.ToList();
        comboBox.SelectedIndex = -1;
    }

    private void ButtonSave_Click(object? sender, EventArgs e)
    {
        try
        {
            if (comboBoxStudentGroup.SelectedIndex < 0 ||
                comboBoxClassroom.SelectedIndex < 0 ||
                comboBoxTeacher.SelectedIndex < 0 ||
                comboBoxCurriculumEntry.SelectedIndex < 0 ||
                comboBoxLessonType.SelectedIndex < 1)
            {
                throw new Exception("Имеются незаполненные поля");
            }

            _scheduledLessonRepository.CreateScheduledLesson(ScheduledLesson.CreateOperation(
                0,
                Convert.ToInt32(comboBoxStudentGroup.SelectedValue),
                Convert.ToInt32(comboBoxClassroom.SelectedValue),
                Convert.ToInt32(comboBoxTeacher.SelectedValue),
                Convert.ToInt32(comboBoxCurriculumEntry.SelectedValue),
                dateTimePickerLessonDate.Value,
                Convert.ToInt32(numericUpDownPairNumber.Value),
                (LessonType)comboBoxLessonType.SelectedValue!));
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка при сохранении", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ButtonCancel_Click(object? sender, EventArgs e) => Close();
}