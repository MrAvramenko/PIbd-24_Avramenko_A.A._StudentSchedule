using Unity;

namespace StudentSchedule.Forms;

public class MainForm : Form
{
    private readonly IUnityContainer _container;

    public MainForm(IUnityContainer container)
    {
        _container = container ?? throw new ArgumentNullException(nameof(container));

        Text = "Составление расписания";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(900, 600);

        var menuStrip = new MenuStrip { Name = "menuStripMain" };
        var directoriesItem = new ToolStripMenuItem("Справочники") { Name = "directoriesToolStripMenuItem" };
        var operationsItem = new ToolStripMenuItem("Операции") { Name = "operationsToolStripMenuItem" };
        var reportsItem = new ToolStripMenuItem("Отчеты") { Name = "reportsToolStripMenuItem" };

        var classroomsItem = new ToolStripMenuItem("Аудитории") { Name = "classroomsToolStripMenuItem" };
        classroomsItem.Click += (_, _) => OpenForm<ClassroomsForm>();
        directoriesItem.DropDownItems.Add(classroomsItem);

        menuStrip.Items.Add(directoriesItem);
        menuStrip.Items.Add(operationsItem);
        menuStrip.Items.Add(reportsItem);
        MainMenuStrip = menuStrip;
        Controls.Add(menuStrip);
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