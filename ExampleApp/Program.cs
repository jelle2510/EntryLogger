using System.Globalization;
using EntryLogging;

var logger = new CsvEntryLogger<ExampleLoggableEntry>(Console.Out);
await logger.InitializeAsync();
await logger.LogItemAsync(new ExampleLoggableEntry(int.MaxValue)
{
    MyPublicString = "Hello, World!",
    MyPublicDouble = double.NaN
});
await logger.LogItemAsync(new ExampleLoggableEntry(69)
{
    MyPublicString = "Foo",
    MyPublicDouble = 3.14
});
await logger.LogItemAsync(new ExampleLoggableEntry(420)
{
    MyPublicString = "Bar",
    MyPublicDouble = 1.42
}, CultureInfo.GetCultureInfo("nl-NL"));

internal class ExampleLoggableEntry(int myPrivateInt) : ILoggableEntry<ExampleLoggableEntry>
{
    private static readonly LoggablePropertyFactory<ExampleLoggableEntry> LoggablePropertyFactory = new();

    public static IEnumerable<ILoggableProperty<ExampleLoggableEntry>> LoggableProperties { get; } =
    [
        LoggablePropertyFactory.CreateBasic(nameof(MyPublicString), self => self.MyPublicString),
        LoggablePropertyFactory.CreateBasic(nameof(MyPublicDouble), self => self.MyPublicDouble),
        LoggablePropertyFactory.CreateBasic(nameof(_myPrivateInt), self => self._myPrivateInt)
    ];

    public string MyPublicString { get; set; } = string.Empty;
    public double MyPublicDouble { get; set; }

    private readonly int _myPrivateInt = myPrivateInt;
}