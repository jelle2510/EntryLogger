namespace EntryLogging;

public interface ILoggableProperty<in TEntry>
    where TEntry : ILoggableEntry<TEntry>
{
    string Name { get; }
    string? GetFormattedValue(TEntry entry, IFormatProvider? formatProvider = null);
}