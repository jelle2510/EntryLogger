namespace EntryLogging;

public class CsvEntryLogger<TEntry>(TextWriter textWriter) : IEntryLogger<TEntry>
    where TEntry : ILoggableEntry<TEntry>
{
    private const string PropertyDelimiter = ",";

    private static string CsvEscape(string? input)
    {
        if (input == null)
            return string.Empty;

        var containsSpecialChars =
            input.Contains(',') ||
            input.Contains('"') ||
            input.Contains('\r') ||
            input.Contains('\n');

        if (!containsSpecialChars)
            return input;

        var escaped = input.Replace("\"", "\"\"");
        return $"\"{escaped}\"";
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await textWriter.WriteLineAsync(string.Join(
            PropertyDelimiter,
            TEntry.LoggableProperties
                .Select(loggableProperty =>
                    CsvEscape(loggableProperty.Name))));
        await textWriter.FlushAsync(cancellationToken);
    }

    public async Task LogItemAsync(TEntry entry, IFormatProvider? formatProvider = null, CancellationToken cancellationToken = default)
    {
        await textWriter.WriteLineAsync(string.Join(
            PropertyDelimiter,
            TEntry.LoggableProperties
                .Select(loggableProperty =>
                    CsvEscape(loggableProperty.GetFormattedValue(entry, formatProvider)))));
        await textWriter.FlushAsync(cancellationToken);
    }
}