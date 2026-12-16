using StudentSchedule.Documents;
using Unity;

namespace StudentSchedule.Forms;

public partial class FormLessonChartReport : Form
{
    private readonly IUnityContainer _container;

    public FormLessonChartReport(IUnityContainer container)
    {
        InitializeComponent();
        _container = container ?? throw new ArgumentNullException(nameof(container));
        dateTimePickerDate.Value = DateTime.Today;
    }

    private void ButtonBuildClick(object? sender, EventArgs e)
    {
        try
        {
            using var dialog = new SaveFileDialog
            {
                Filter = "Документы PDF (*.pdf)|*.pdf",
                DefaultExt = "pdf",
                AddExtension = true,
                FileName = "Диаграмма занятий.pdf"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            var created = _container.Resolve<LessonChartReport>().CreateChart(
                dialog.FileName,
                dateTimePickerDate.Value);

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