using StudentSchedule.Documents;
using StudentSchedule.Repositories;
using Unity;

namespace StudentSchedule.Forms;

public partial class FormTeacherReport : Form
{
    private readonly IUnityContainer _container;

    public FormTeacherReport(IUnityContainer container, ITeacherRepository teacherRepository)
    {
        InitializeComponent();
        _container = container ?? throw new ArgumentNullException(nameof(container));
        ArgumentNullException.ThrowIfNull(teacherRepository);

        comboBoxTeacher.DisplayMember = "FullName";
        comboBoxTeacher.ValueMember = "Id";
        comboBoxTeacher.DataSource = teacherRepository.ReadTeachers().ToList();
        comboBoxTeacher.SelectedIndex = -1;

        dateTimePickerTo.Value = DateTime.Today;
        dateTimePickerFrom.Value = DateTime.Today.AddMonths(-1);
    }

    private void ButtonBuildClick(object? sender, EventArgs e)
    {
        try
        {
            if (comboBoxTeacher.SelectedValue is null)
            {
                throw new InvalidOperationException("Выберите преподавателя.");
            }

            if (dateTimePickerTo.Value.Date < dateTimePickerFrom.Value.Date)
            {
                throw new InvalidOperationException("Дата окончания периода не может быть раньше даты начала.");
            }

            using var dialog = new SaveFileDialog
            {
                Filter = "Таблицы Excel (*.xlsx)|*.xlsx",
                DefaultExt = "xlsx",
                AddExtension = true,
                FileName = "Операции преподавателя.xlsx"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            var created = _container.Resolve<TeacherOperationsReport>().CreateTable(
                dialog.FileName,
                Convert.ToInt32(comboBoxTeacher.SelectedValue),
                dateTimePickerFrom.Value,
                dateTimePickerTo.Value);

            if (created)
            {
                MessageBox.Show("Документ сформирован.", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("При формировании документа произошла ошибка. Подробности записаны в журнал.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ButtonCancelClick(object? sender, EventArgs e)
    {
        Close();
    }
}