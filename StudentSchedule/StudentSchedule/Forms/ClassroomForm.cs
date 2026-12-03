using StudentSchedule.Entities;
using StudentSchedule.Enums;
using StudentSchedule.Repositories;

namespace StudentSchedule.Forms;

public class ClassroomForm : Form
{
    private readonly IClassroomRepository _classroomRepository;
    private int? _classroomId;
    private readonly TextBox _textBoxNumber = new() { Name = "textBoxNumber", Location = new Point(170, 20), Width = 200 };
    private readonly NumericUpDown _numericUpDownCapacity = new() { Name = "numericUpDownCapacity", Location = new Point(170, 60), Width = 200, Minimum = 1, Maximum = 10000, Value = 1 };
    private readonly ComboBox _comboBoxRoomType = new() { Name = "comboBoxRoomType", Location = new Point(170, 100), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };

    public int Id
    {
        set
        {
            try
            {
                var classroom = _classroomRepository.ReadClassroomById(value) ?? throw new InvalidDataException(nameof(Classroom));
                _textBoxNumber.Text = classroom.Number;
                _numericUpDownCapacity.Value = classroom.Capacity;
                _comboBoxRoomType.SelectedValue = classroom.RoomType;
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
        _classroomRepository = classroomRepository ?? throw new ArgumentNullException(nameof(classroomRepository));

        Text = "Аудитория";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(400, 200);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        _comboBoxRoomType.DisplayMember = "Name";
        _comboBoxRoomType.ValueMember = "Value";
        _comboBoxRoomType.DataSource = Enum.GetValues<RoomType>().Select(x => new { Value = x, Name = x.GetDescription() }).ToList();

        var buttonSave = new Button { Name = "buttonSave", Text = "Сохранить", Location = new Point(170, 150), AutoSize = true };
        var buttonCancel = new Button { Name = "buttonCancel", Text = "Отмена", Location = new Point(280, 150), AutoSize = true };
        buttonSave.Click += ButtonSave_Click;
        buttonCancel.Click += (_, _) => Close();

        Controls.Add(new Label { Text = "Номер аудитории", Location = new Point(20, 23), AutoSize = true });
        Controls.Add(new Label { Text = "Количество мест", Location = new Point(20, 63), AutoSize = true });
        Controls.Add(new Label { Text = "Тип аудитории", Location = new Point(20, 103), AutoSize = true });
        Controls.AddRange([_textBoxNumber, _numericUpDownCapacity, _comboBoxRoomType, buttonSave, buttonCancel]);
    }

    private void ButtonSave_Click(object? sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(_textBoxNumber.Text) || _comboBoxRoomType.SelectedIndex < 1)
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

    private Classroom CreateClassroom(int id) => Classroom.CreateEntity(id, _textBoxNumber.Text.Trim(), Convert.ToInt32(_numericUpDownCapacity.Value), (RoomType)_comboBoxRoomType.SelectedValue!);
}