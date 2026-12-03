using StudentSchedule.Implementations;
using StudentSchedule.Repositories;
using StudentSchedule.Forms;
using Unity;
using Unity.Lifetime;

namespace StudentSchedule;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        using var container = CreateContainer();
        Application.Run(container.Resolve<MainForm>());
    }

    private static IUnityContainer CreateContainer()
    {
        var container = new UnityContainer();

        container.RegisterType<IClassroomRepository, ClassroomRepository>(new TransientLifetimeManager());
        container.RegisterType<IStudentGroupRepository, StudentGroupRepository>(new TransientLifetimeManager());
        container.RegisterType<ITeacherRepository, TeacherRepository>(new TransientLifetimeManager());
        container.RegisterType<ICurriculumEntryRepository, CurriculumEntryRepository>(new TransientLifetimeManager());
        container.RegisterType<ITeachingAssignmentRepository, TeachingAssignmentRepository>(new TransientLifetimeManager());
        container.RegisterType<IScheduledLessonRepository, ScheduledLessonRepository>(new TransientLifetimeManager());
        container.RegisterType<ITeachingAssignmentItemRepository, TeachingAssignmentItemRepository>(new TransientLifetimeManager());

        return container;
    }
}