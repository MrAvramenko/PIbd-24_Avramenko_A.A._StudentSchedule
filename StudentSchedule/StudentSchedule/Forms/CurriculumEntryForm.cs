using StudentSchedule.Entities;
using StudentSchedule.Repositories;

namespace StudentSchedule.Forms;

public partial class CurriculumEntryForm : Form
{
    private readonly ICurriculumEntryRepository _curriculumEntryRepository;

    public CurriculumEntryForm(ICurriculumEntryRepository curriculumEntryRepository)
    {
        InitializeComponent();
        _curriculumEntryRepository = curriculumEntryRepository ?? throw new ArgumentNullException(nameof(curriculumEntryRepository));
    }

    private void ButtonSave_Click(object? sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(textBoxDisciplineName.Text))
            {
                throw new Exception("Имеются незаполненные поля");
            }

            if (numericUpDownLectureCount.Value + numericUpDownLaboratoryCount.Value == 0)
            {
                throw new Exception("В плане должно быть хотя бы одно занятие");
            }

            _curriculumEntryRepository.CreateCurriculumEntry(CurriculumEntry.CreateOperation(
                0,
                Convert.ToInt32(numericUpDownCourse.Value),
                textBoxDisciplineName.Text.Trim(),
                Convert.ToInt32(numericUpDownLectureCount.Value),
                Convert.ToInt32(numericUpDownLaboratoryCount.Value)));
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка при сохранении", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ButtonCancel_Click(object? sender, EventArgs e) => Close();
}