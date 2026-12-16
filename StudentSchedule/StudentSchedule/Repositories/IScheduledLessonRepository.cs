using StudentSchedule.Entities;

namespace StudentSchedule.Repositories;

public interface IScheduledLessonRepository
{
    IEnumerable<ScheduledLesson> ReadScheduledLessons();

    void CreateScheduledLesson(ScheduledLesson scheduledLesson);
}