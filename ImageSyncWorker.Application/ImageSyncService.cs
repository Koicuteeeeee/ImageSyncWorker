using ImageSyncWorker.Core.Entities;
using ImageSyncWorker.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace ImageSyncWorker.Application;

public class ImageSyncService
{
    private readonly IFileScanner _scanner;
    private readonly IStorageService _storage;
    private readonly IImageLogRepository _repository;
    private readonly ILogger<ImageSyncService> _logger;

    public ImageSyncService(
        IFileScanner scanner,
        IStorageService storage,
        IImageLogRepository repository,
        ILogger<ImageSyncService> logger)
    {
        _scanner = scanner;
        _storage = storage;
        _repository = repository;
        _logger = logger;
    }

    /// <summary>
    /// Chạy quét ảnh từ thư mục, upload lên storage và lưu DB
    /// </summary>
    public async Task RunAsync(string rootPath, string storageRoot)
    {
        _logger.LogInformation("Scanning folder: {path}", rootPath);

        var groups = _scanner.Scan(rootPath);

        foreach (var group in groups)
        {
            if (await _repository.ExistsAsync(group.EventId))
            {
                _logger.LogInformation("Event {id} đã tồn tại trong DB, bỏ qua", group.EventId);
                continue;
            }

            try
            {
                // Upload từng ảnh
                var uploadedUrls = new Dictionary<string, string>();
                foreach (var kv in group.LocalPaths)
                {
                    var relativePath = Path.Combine(group.EventId, $"{group.EventId}_{kv.Key}.jpeg");
                    var url = await _storage.UploadAsync(kv.Value, relativePath);
                    uploadedUrls[kv.Key] = url;
                }

                foreach (var kv in group.StorageUrls)
                {
                    _logger.LogInformation("StorageUrls[{Key}] = {Value}", kv.Key, kv.Value);
                }
                foreach (var kv in group.LocalPaths)
                {
                    _logger.LogInformation("LocalPaths[{Key}] = {Value}", kv.Key, kv.Value);
                }
                group.StorageUrls = uploadedUrls;

                // Insert vào DB
                await _repository.InsertEventAsync(group, "Uploaded");

                _logger.LogInformation("Inserted EventId {id} vào DB", group.EventId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi xử lý EventId {id}", group.EventId);
            }
        }

        _logger.LogInformation("Hoàn thành sync ảnh");
    }
}
