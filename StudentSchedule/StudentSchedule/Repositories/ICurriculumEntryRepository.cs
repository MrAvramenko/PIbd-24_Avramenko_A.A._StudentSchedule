using StudentSchedule.Entities;

namespace StudentSchedule.Repositories;

public interface ICurriculumEntryRepository
{
    IEnumerable<CurriculumEntry> ReadCurriculumEntries();

    void CreateCurriculumEntry(CurriculumEntry curriculumEntry);
}