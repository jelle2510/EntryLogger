namespace EntryLogging;

public interface ILoggableEntry<in TSelf>
    where TSelf : ILoggableEntry<TSelf>
{
    public static abstract IEnumerable<ILoggableProperty<TSelf>> LoggableProperties { get; }
}