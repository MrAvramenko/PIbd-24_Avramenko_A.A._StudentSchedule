using StudentSchedule.Entities;
using StudentSchedule.Repositories;

namespace StudentSchedule.Implementations;

internal class CurriculumEntryRepository : ICurriculumEntryRepository
{
    public void CreateCurriculumEntry(CurriculumEntry curriculumEntry)
    {
    }

    public IEnumerable<CurriculumEntry> ReadCurriculumEntries()
    {
        return [];
    }
}