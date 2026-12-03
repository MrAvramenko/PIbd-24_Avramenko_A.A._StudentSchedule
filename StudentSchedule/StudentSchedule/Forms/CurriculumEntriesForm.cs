using StudentSchedule.Repositories;
using Unity;

namespace StudentSchedule.Forms;

public partial class CurriculumEntriesForm : Form
{
    private readonly IUnityContainer _container;
    private readonly ICurriculumEntryRepository _curriculumEntryRepository;

    public CurriculumEntriesForm(IUnityContainer container, ICurriculumEntryRepository curriculumEntryRepository)
    {
        InitializeComponent();
        _container = container ?? throw new ArgumentNullException(nameof(container));
        _curriculumEntryRepository = curriculumEntryRepository ?? throw new ArgumentNullException(nameof(curriculumEntryRepository));
    }

    private void CurriculumEntriesForm_Load(object? sender, EventArgs e)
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
            _container.Resolve<CurriculumEntryForm>().ShowDialog();
            LoadList();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка при добавлении", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadList()
    {
        dataGridViewData.DataSource = _curriculumEntryRepository.ReadCurriculumEntries().ToList();
        if (dataGridViewData.Columns.Contains("Id"))
        {
            dataGridViewData.Columns["Id"]!.Visible = false;
        }
    }
}