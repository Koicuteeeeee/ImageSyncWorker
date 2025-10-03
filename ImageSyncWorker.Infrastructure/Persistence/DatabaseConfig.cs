namespace ImageSyncWorker.Infrastructure.Persistence;

public class DatabaseConfig     
{
    public string ConnectionString { get; set; } = string.Empty;
    public string TableName { get; set; } = string.Empty;
    public string EventIdColumn { get; set; } = "EventId";
    public List<string> ImageColumns { get; set; } = new();
    public List<string> LocalPathColumns { get; set; } = new();
    public string? StatusColumn { get; set; }
    public string DefaultStatus { get; set; } = "Uploaded";
}
