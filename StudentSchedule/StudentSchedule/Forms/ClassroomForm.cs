using StudentSchedule.Entities;
using StudentSchedule.Enums;
using StudentSchedule.Repositories;

namespace StudentSchedule.Forms;

public partial class ClassroomForm : Form
{
    private readonly IClassroomRepository _classroomRepository;
    private int? _classroomId;

    public int Id
    {
        set
        {
            try
            {
                var classroom = _classroomRepository.ReadClassroomById(value)
                    ?? throw new InvalidDataException(nameof(Classroom));
                textBoxNumber.Text = classroom.Number;
                numericUpDownCapacity.Value = classroom.Capacity;
                comboBoxRoomType.SelectedValue = classroom.RoomType;
                _classroomId = value;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при получении данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    public ClassroomForm(IClassroomRepository classroomRepository)
    {
        InitializeComponent();
        _classroomRepository = classroomRepository ?? throw new ArgumentNullException(nameof(classroomRepository));

        comboBoxRoomType.DisplayMember = "Name";
        comboBoxRoomType.ValueMember = "Value";
        comboBoxRoomType.DataSource = Enum.GetValues<RoomType>()
            .Select(x => new { Value = x, Name = x.GetDescription() })
            .ToList();
    }

    private void ButtonSave_Click(object? sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(textBoxNumber.Text) || comboBoxRoomType.SelectedIndex < 1)
            {
                throw new Exception("Имеются незаполненные поля");
            }

            if (_classroomId.HasValue)
            {
                _classroomRepository.UpdateClassroom(CreateClassroom(_classroomId.Value));
            }
            else
            {
                _classroomRepository.CreateClassroom(CreateClassroom(0));
            }

            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка при сохранении", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ButtonCancel_Click(object? sender, EventArgs e) => Close();

    private Classroom CreateClassroom(int id) => Classroom.CreateEntity(
        id,
        textBoxNumber.Text.Trim(),
        Convert.ToInt32(numericUpDownCapacity.Value),
        (RoomType)comboBoxRoomType.SelectedValue!);
}