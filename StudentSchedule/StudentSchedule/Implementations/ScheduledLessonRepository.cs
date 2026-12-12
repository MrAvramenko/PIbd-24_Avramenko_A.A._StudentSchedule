using StudentSchedule.Entities;
using StudentSchedule.Repositories;

namespace StudentSchedule.Implementations;

internal class ScheduledLessonRepository : IScheduledLessonRepository
{
    public void CreateScheduledLesson(ScheduledLesson scheduledLesson)
    {
    }

    public IEnumerable<ScheduledLesson> ReadScheduledLessons()
    {
        return [];
    }
}