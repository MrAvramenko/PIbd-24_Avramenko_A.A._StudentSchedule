using StudentSchedule.Documents;
using Unity;

namespace StudentSchedule.Forms;

public partial class FormDirectoryReport : Form
{
    private readonly IUnityContainer _container;

    public FormDirectoryReport(IUnityContainer container)
    {
        InitializeComponent();
        _container = container ?? throw new ArgumentNullException(nameof(container));
    }

    private void ButtonBuildClick(object? sender, EventArgs e)
    {
        try
        {
            if (!checkBoxClassrooms.Checked
                && !checkBoxStudentGroups.Checked
                && !checkBoxTeachers.Checked
                && !checkBoxCurriculumEntries.Checked)
            {
                throw new InvalidOperationException("Выберите хотя бы один справочник.");
            }

            using var dialog = new SaveFileDialog
            {
                Filter = "Документы Word (*.docx)|*.docx",
                DefaultExt = "docx",
                AddExtension = true,
                FileName = "Справочники.docx"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            var created = _container.Resolve<DocReport>().CreateDoc(
                dialog.FileName,
                checkBoxClassrooms.Checked,
                checkBoxStudentGroups.Checked,
                checkBoxTeachers.Checked,
                checkBoxCurriculumEntries.Checked);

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