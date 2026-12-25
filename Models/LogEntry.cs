public class LogEntry
{
    public DateTime Timestamp   { get; set; }
    public int      Severity    { get; set; }
    public string   ServiceName { get; set; } = string.Empty;
    public string   Message     { get; set; } = string.Empty;
    public string?  Exception   { get; set; }
}