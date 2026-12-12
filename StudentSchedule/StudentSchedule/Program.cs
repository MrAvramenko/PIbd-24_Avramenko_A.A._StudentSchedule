using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Serilog;
using StudentSchedule.Data;
using StudentSchedule.Forms;
using StudentSchedule.Implementations;
using StudentSchedule.Repositories;
using Unity;
using Unity.Lifetime;
using Unity.Microsoft.Logging;

namespace StudentSchedule;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            using var container = CreateContainer();
            Log.Information("Приложение запущено");
            Application.Run(container.Resolve<MainForm>());
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Критическая ошибка при работе приложения");
            throw;
        }
        finally
        {
            Log.Information("Приложение остановлено");
            Log.CloseAndFlush();
        }
    }

    private static IUnityContainer CreateContainer()
    {
        var container = new UnityContainer();

        container.AddExtension(new LoggingExtension(CreateLoggerFactory()));

        container.RegisterType<DataContext>(new TransientLifetimeManager());

        container.RegisterType<IClassroomRepository, ClassroomRepository>(new TransientLifetimeManager());
        container.RegisterType<IStudentGroupRepository, StudentGroupRepository>(new TransientLifetimeManager());
        container.RegisterType<ITeacherRepository, TeacherRepository>(new TransientLifetimeManager());
        container.RegisterType<ICurriculumEntryRepository, CurriculumEntryRepository>(new TransientLifetimeManager());
        container.RegisterType<ITeachingAssignmentRepository, TeachingAssignmentRepository>(new TransientLifetimeManager());
        container.RegisterType<IScheduledLessonRepository, ScheduledLessonRepository>(new TransientLifetimeManager());
        container.RegisterType<ITeachingAssignmentItemRepository, TeachingAssignmentItemRepository>(new TransientLifetimeManager());

        return container;
    }

    private static LoggerFactory CreateLoggerFactory()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .CreateLogger();

        var loggerFactory = new LoggerFactory();
        loggerFactory.AddSerilog(Log.Logger);
        return loggerFactory;
    }
}