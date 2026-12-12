using StudentSchedule.Repositories;
using Unity;

namespace StudentSchedule.Forms;

public partial class ScheduledLessonsForm : Form
{
    private readonly IUnityContainer _container;
    private readonly IScheduledLessonRepository _scheduledLessonRepository;

    public ScheduledLessonsForm(IUnityContainer container, IScheduledLessonRepository scheduledLessonRepository)
    {
        InitializeComponent();
        _container = container ?? throw new ArgumentNullException(nameof(container));
        _scheduledLessonRepository = scheduledLessonRepository ?? throw new ArgumentNullException(nameof(scheduledLessonRepository));
    }

    private void ScheduledLessonsForm_Load(object? sender, EventArgs e)
    {
        try
        {
            LoadList();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка при загрузке", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ButtonAdd_Click(object? sender, EventArgs e)
    {
        try
        {
            _container.Resolve<ScheduledLessonForm>().ShowDialog();
            LoadList();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка при добавлении", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadList()
    {
        dataGridViewData.DataSource = _scheduledLessonRepository.ReadScheduledLessons().ToList();
        if (dataGridViewData.Columns.Contains("Id"))
        {
            dataGridViewData.Columns["Id"]!.Visible = false;
        }
    }
}