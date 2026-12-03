using StudentSchedule.Entities;
using StudentSchedule.Repositories;

namespace StudentSchedule.Forms;

public partial class TeacherForm : Form
{
    private readonly ITeacherRepository _teacherRepository;
    private int? _teacherId;

    public int Id
    {
        set
        {
            try
            {
                var teacher = _teacherRepository.ReadTeacherById(value)
                    ?? throw new InvalidDataException(nameof(Teacher));
                textBoxFullName.Text = teacher.FullName;
                _teacherId = value;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при получении данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    public TeacherForm(ITeacherRepository teacherRepository)
    {
        InitializeComponent();
        _teacherRepository = teacherRepository ?? throw new ArgumentNullException(nameof(teacherRepository));
    }

    private void ButtonSave_Click(object? sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(textBoxFullName.Text))
            {
                throw new Exception("Имеются незаполненные поля");
            }

            if (_teacherId.HasValue)
            {
                _teacherRepository.UpdateTeacher(CreateTeacher(_teacherId.Value));
            }
            else
            {
                _teacherRepository.CreateTeacher(CreateTeacher(0));
            }

            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка при сохранении", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ButtonCancel_Click(object? sender, EventArgs e) => Close();

    private Teacher CreateTeacher(int id) => Teacher.CreateEntity(id, textBoxFullName.Text.Trim());
}