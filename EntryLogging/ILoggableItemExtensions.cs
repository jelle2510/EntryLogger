using System.Collections.Immutable;

namespace EntryLogging;

public static class ILoggableItemExtensions
{
    public static IImmutableDictionary<string, string?> AsDictionary<TLoggableItem>(this TLoggableItem item, IFormatProvider? formatProvider = null)
        where TLoggableItem : ILoggableEntry<TLoggableItem>
    {
        var dictionary = new Dictionary<string, string?>();
        foreach (var property in TLoggableItem.LoggableProperties)
        {
            dictionary[property.Name] = property.GetFormattedValue(item,  formatProvider);
        }
        return dictionary.ToImmutableDictionary();
    }
}