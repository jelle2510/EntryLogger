namespace EntryLogging;

public interface IEntryLogger<in TEntry>
    where TEntry : ILoggableEntry<TEntry>
{
    Task InitializeAsync(CancellationToken cancellationToken = default);
    Task LogItemAsync(TEntry entry, IFormatProvider? formatProvider = null, CancellationToken cancellationToken = default);
}