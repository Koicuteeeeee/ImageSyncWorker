namespace ImageSyncWorker.Core.Entities;

public class ImageGroup
{
    /// <summary>
    /// Mã sự kiện (ví dụ: timestamp hoặc id ảnh)
    /// </summary>
    public string EventId { get; set; } = string.Empty;

    /// <summary>
    /// Đường dẫn ảnh local (key = loại ảnh: Front, Plate, Overview…)
    /// </summary>
    public Dictionary<string, string> LocalPaths { get; set; } = new();

    /// <summary>
    /// Đường dẫn ảnh sau khi upload lên storage
    /// </summary>
    public Dictionary<string, string> StorageUrls { get; set; } = new();
    
}
