using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace E_Commerce_Full_Stack_main.Data.Converters;

public sealed class UtcDateTimeConverter : ValueConverter<DateTime, DateTime>
{
    public UtcDateTimeConverter()
        : base(
            value => value,
            value => DateTime.SpecifyKind(value, DateTimeKind.Utc))
    {
    }
}
