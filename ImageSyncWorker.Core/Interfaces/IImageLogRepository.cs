using ImageSyncWorker.Core.Entities;

namespace ImageSyncWorker.Core.Interfaces;

public interface IImageLogRepository
{
    /// <summary>
    /// Kiểm tra xem event đã tồn tại trong DB chưa
    /// </summary>
    Task<bool> ExistsAsync(string eventId);

    /// <summary>
    /// Insert log cho event mới vào DB
    /// </summary>
    Task InsertEventAsync(ImageGroup group, string? status = null);
}
