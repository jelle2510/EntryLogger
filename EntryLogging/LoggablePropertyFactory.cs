namespace EntryLogging;

public class LoggablePropertyFactory<TEntry>
    where TEntry : ILoggableEntry<TEntry>
{
    private class BasicLoggableProperty : ILoggableProperty<TEntry>
    {
        public string Name { get; }
        private readonly Func<TEntry, IFormatProvider?, string?> _valueProvider;
    
        public BasicLoggableProperty(string name, Func<TEntry, string?> propertyGetter)
        {
            Name = name;
            _valueProvider = (entry, _) => propertyGetter(entry);
        }
    
        public BasicLoggableProperty(string name, Func<TEntry, IFormattable> propertyGetter, string? format)
        {
            Name = name;
            _valueProvider = (entry, formatProvider) => propertyGetter(entry).ToString(format, formatProvider);
        }
    
        public string? GetFormattedValue(TEntry entry, IFormatProvider? formatProvider = null)
        {
            return _valueProvider.Invoke(entry, formatProvider);
        }
    }

    public ILoggableProperty<TEntry> CreateBasic(string name, Func<TEntry, string?> propertyGetter)
    {
        return new BasicLoggableProperty(name, propertyGetter);
    }

    public ILoggableProperty<TEntry> CreateBasic(string name, Func<TEntry, IFormattable> propertyGetter, string? format = null)
    {
        return new BasicLoggableProperty(name, propertyGetter, format);
    }
}