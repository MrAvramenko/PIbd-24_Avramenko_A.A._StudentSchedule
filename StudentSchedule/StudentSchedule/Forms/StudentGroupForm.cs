using StudentSchedule.Entities;
using StudentSchedule.Repositories;

namespace StudentSchedule.Forms;

public partial class StudentGroupForm : Form
{
    private readonly IStudentGroupRepository _studentGroupRepository;
    private int? _studentGroupId;

    public int Id
    {
        set
        {
            try
            {
                var studentGroup = _studentGroupRepository.ReadStudentGroupById(value)
                    ?? throw new InvalidDataException(nameof(StudentGroup));
                textBoxName.Text = studentGroup.Name;
                numericUpDownSize.Value = studentGroup.Size;
                numericUpDownCourse.Value = studentGroup.Course;
                _studentGroupId = value;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при получении данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    public StudentGroupForm(IStudentGroupRepository studentGroupRepository)
    {
        InitializeComponent();
        _studentGroupRepository = studentGroupRepository ?? throw new ArgumentNullException(nameof(studentGroupRepository));
    }

    private void ButtonSave_Click(object? sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                throw new Exception("Имеются незаполненные поля");
            }

            if (_studentGroupId.HasValue)
            {
                _studentGroupRepository.UpdateStudentGroup(CreateStudentGroup(_studentGroupId.Value));
            }
            else
            {
                _studentGroupRepository.CreateStudentGroup(CreateStudentGroup(0));
            }

            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка при сохранении", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ButtonCancel_Click(object? sender, EventArgs e) => Close();

    private StudentGroup CreateStudentGroup(int id) => StudentGroup.CreateEntity(
        id,
        textBoxName.Text.Trim(),
        Convert.ToInt32(numericUpDownSize.Value),
        Convert.ToInt32(numericUpDownCourse.Value));
}