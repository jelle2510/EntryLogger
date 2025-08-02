using System.Text.Json;

namespace EntryLogging;

public class JsonLineEntryLogger<TItem>(TextWriter textWriter) : IEntryLogger<TItem>
    where TItem : ILoggableEntry<TItem>
{
    public Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }

    public async Task LogItemAsync(TItem entry, IFormatProvider? formatProvider = null, CancellationToken cancellationToken = default)
    {
        await textWriter.WriteLineAsync(
            JsonSerializer.Serialize(
                entry.AsDictionary()
            ));
        await textWriter.FlushAsync(cancellationToken);
    }
}