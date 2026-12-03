using StudentSchedule.Repositories;
using Unity;

namespace StudentSchedule.Forms;

public partial class TeachingAssignmentsForm : Form
{
    private readonly IUnityContainer _container;
    private readonly ITeachingAssignmentRepository _teachingAssignmentRepository;

    public TeachingAssignmentsForm(IUnityContainer container, ITeachingAssignmentRepository teachingAssignmentRepository)
    {
        InitializeComponent();
        _container = container ?? throw new ArgumentNullException(nameof(container));
        _teachingAssignmentRepository = teachingAssignmentRepository ?? throw new ArgumentNullException(nameof(teachingAssignmentRepository));
    }

    private void TeachingAssignmentsForm_Load(object? sender, EventArgs e)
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
            _container.Resolve<TeachingAssignmentForm>().ShowDialog();
            LoadList();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка при добавлении", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadList()
    {
        dataGridViewData.DataSource = _teachingAssignmentRepository.ReadTeachingAssignments().ToList();
        if (dataGridViewData.Columns.Contains("Id"))
        {
            dataGridViewData.Columns["Id"]!.Visible = false;
        }
    }
}