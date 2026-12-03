using StudentSchedule.Repositories;
using Unity;

namespace StudentSchedule.Forms;

public class ClassroomsForm : Form
{
    private readonly IUnityContainer _container;
    private readonly IClassroomRepository _classroomRepository;
    private readonly DataGridView _dataGridViewData = new()
    {
        Name = "dataGridViewData",
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        AllowUserToResizeRows = false,
        MultiSelect = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        RowHeadersVisible = false
    };

    public ClassroomsForm(IUnityContainer container, IClassroomRepository classroomRepository)
    {
        _container = container ?? throw new ArgumentNullException(nameof(container));
        _classroomRepository = classroomRepository ?? throw new ArgumentNullException(nameof(classroomRepository));

        Text = "Аудитории";
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(700, 450);

        var buttonsPanel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 45, Padding = new Padding(5) };
        var buttonAdd = new Button { Name = "buttonAdd", Text = "Добавить", AutoSize = true };
        var buttonUpdate = new Button { Name = "buttonUpdate", Text = "Изменить", AutoSize = true };
        var buttonDelete = new Button { Name = "buttonDelete", Text = "Удалить", AutoSize = true };
        buttonAdd.Click += ButtonAdd_Click;
        buttonUpdate.Click += ButtonUpdate_Click;
        buttonDelete.Click += ButtonDelete_Click;
        buttonsPanel.Controls.AddRange([buttonAdd, buttonUpdate, buttonDelete]);

        Controls.Add(_dataGridViewData);
        Controls.Add(buttonsPanel);
        Load += ClassroomsForm_Load;
    }

    private void ClassroomsForm_Load(object? sender, EventArgs e)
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
            _container.Resolve<ClassroomForm>().ShowDialog();
            LoadList();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка при добавлении", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ButtonUpdate_Click(object? sender, EventArgs e)
    {
        if (!TryGetIdentifierFromSelectedRow(out var findId))
        {
            return;
        }

        try
        {
            var form = _container.Resolve<ClassroomForm>();
            form.Id = findId;
            form.ShowDialog();
            LoadList();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка при изменении", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ButtonDelete_Click(object? sender, EventArgs e)
    {
        if (!TryGetIdentifierFromSelectedRow(out var findId))
        {
            return;
        }

        if (MessageBox.Show("Удалить запись?", "Удаление", MessageBoxButtons.YesNo) != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _classroomRepository.DeleteClassroom(findId);
            LoadList();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка при удалении", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadList()
    {
        _dataGridViewData.DataSource = _classroomRepository.ReadClassrooms().ToList();
        if (_dataGridViewData.Columns.Contains("Id"))
        {
            _dataGridViewData.Columns["Id"]!.Visible = false;
        }
    }

    private bool TryGetIdentifierFromSelectedRow(out int id)
    {
        id = 0;
        if (_dataGridViewData.SelectedRows.Count < 1)
        {
            MessageBox.Show("Нет выбранной записи", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }

        id = Convert.ToInt32(_dataGridViewData.SelectedRows[0].Cells["Id"].Value);
        return true;
    }
}