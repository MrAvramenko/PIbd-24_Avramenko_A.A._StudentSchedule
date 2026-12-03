using StudentSchedule.Entities;
using StudentSchedule.Enums;
using StudentSchedule.Repositories;

namespace StudentSchedule.Forms;

public partial class TeachingAssignmentForm : Form
{
    private readonly ITeachingAssignmentRepository _teachingAssignmentRepository;

    public TeachingAssignmentForm(
        ITeachingAssignmentRepository teachingAssignmentRepository,
        ITeacherRepository teacherRepository,
        ICurriculumEntryRepository curriculumEntryRepository)
    {
        InitializeComponent();
        _teachingAssignmentRepository = teachingAssignmentRepository ?? throw new ArgumentNullException(nameof(teachingAssignmentRepository));

        comboBoxTeacher.DisplayMember = "FullName";
        comboBoxTeacher.ValueMember = "Id";
        comboBoxTeacher.DataSource = (teacherRepository ?? throw new ArgumentNullException(nameof(teacherRepository))).ReadTeachers().ToList();
        comboBoxTeacher.SelectedIndex = -1;

        columnCurriculumEntry.DisplayMember = "Name";
        columnCurriculumEntry.ValueMember = "Id";
        columnCurriculumEntry.DataSource = (curriculumEntryRepository ?? throw new ArgumentNullException(nameof(curriculumEntryRepository))).ReadCurriculumEntries().Select(x => new { x.Id, Name = x.FullName }).ToList();
    }

    private void ButtonSave_Click(object? sender, EventArgs e)
    {
        try
        {
            dataGridViewItems.EndEdit();

            if (comboBoxTeacher.SelectedIndex < 0)
            {
                throw new Exception("Имеются незаполненные поля");
            }

            var items = CreateListItemsFromDataGrid();
            if (items.Count == 0)
            {
                throw new Exception("Добавьте хотя бы одну дисциплину");
            }

            _teachingAssignmentRepository.CreateTeachingAssignment(
                TeachingAssignment.CreateOperation(0, Convert.ToInt32(comboBoxTeacher.SelectedValue), items));
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка при сохранении", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ButtonCancel_Click(object? sender, EventArgs e) => Close();

    private void DataGridViewItems_DataError(object? sender, DataGridViewDataErrorEventArgs e) => e.ThrowException = false;

    private List<TeachingAssignmentItem> CreateListItemsFromDataGrid()
    {
        var items = new List<TeachingAssignmentItem>();
        var usedEntries = new HashSet<int>();

        foreach (DataGridViewRow row in dataGridViewItems.Rows)
        {
            if (row.IsNewRow)
            {
                continue;
            }

            if (row.Cells["ColumnCurriculumEntry"].Value is null)
            {
                throw new Exception($"Строка {row.Index + 1}: выберите дисциплину");
            }

            var kinds = LessonKinds.None;
            if (row.Cells["ColumnLecture"].Value is true)
            {
                kinds |= LessonKinds.Lecture;
            }

            if (row.Cells["ColumnLaboratory"].Value is true)
            {
                kinds |= LessonKinds.Laboratory;
            }

            if (kinds == LessonKinds.None)
            {
                throw new Exception($"Строка {row.Index + 1}: выберите вид занятий");
            }

            var entryId = Convert.ToInt32(row.Cells["ColumnCurriculumEntry"].Value);
            if (!usedEntries.Add(entryId))
            {
                throw new Exception($"Строка {row.Index + 1}: дисциплина уже есть в списке");
            }

            items.Add(TeachingAssignmentItem.CreateElement(0, entryId, kinds));
        }

        return items;
    }
}