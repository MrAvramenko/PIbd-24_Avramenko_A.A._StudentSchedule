using Unity;

namespace StudentSchedule.Forms;

public partial class MainForm : Form
{
    private readonly IUnityContainer _container;

    public MainForm(IUnityContainer container)
    {
        InitializeComponent();
        _container = container ?? throw new ArgumentNullException(nameof(container));
    }

    private void ClassroomsToolStripMenuItem_Click(object? sender, EventArgs e) => OpenForm<ClassroomsForm>();

    private void StudentGroupsToolStripMenuItem_Click(object? sender, EventArgs e) => OpenForm<StudentGroupsForm>();

    private void TeachersToolStripMenuItem_Click(object? sender, EventArgs e) => OpenForm<TeachersForm>();

    private void CurriculumEntriesToolStripMenuItem_Click(object? sender, EventArgs e) => OpenForm<CurriculumEntriesForm>();

    private void ScheduledLessonsToolStripMenuItem_Click(object? sender, EventArgs e) => OpenForm<ScheduledLessonsForm>();

    private void TeachingAssignmentsToolStripMenuItem_Click(object? sender, EventArgs e) => OpenForm<TeachingAssignmentsForm>();

    private void DirectoryReportToolStripMenuItem_Click(object sender, EventArgs e)
    {
        try
        {
            _container.Resolve<FormDirectoryReport>().ShowDialog();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void TeacherReportToolStripMenuItem_Click(object sender, EventArgs e)
    {
        try
        {
            _container.Resolve<FormTeacherReport>().ShowDialog();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LessonChartReportToolStripMenuItem_Click(object sender, EventArgs e)
    {
        try
        {
            _container.Resolve<FormLessonChartReport>().ShowDialog();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void OpenForm<T>() where T : Form
    {
        try
        {
            _container.Resolve<T>().ShowDialog();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка при загрузке", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}