using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace StudentSchedule.Implementations;

internal static class DatabaseErrorTranslator
{
    public static Exception Translate(DbUpdateException ex, string? uniqueMessage = null)
    {
        if (ex.InnerException is PostgresException pg)
        {
            if (pg.SqlState == PostgresErrorCodes.ForeignKeyViolation)
            {
                return new InvalidOperationException(
                    "Операция невозможна: запись связана с другими данными.", ex);
            }

            if (pg.SqlState == PostgresErrorCodes.UniqueViolation && uniqueMessage is not null)
            {
                return new InvalidOperationException(uniqueMessage, ex);
            }
        }

        return ex;
    }
}