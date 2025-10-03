using ImageSyncWorker.Core.Entities;

namespace ImageSyncWorker.Core.Interfaces;

public interface IFileScanner
{
    /// <summary>
    /// Quét thư mục, gom nhóm ảnh theo EventId
    /// </summary>
    IEnumerable<ImageGroup> Scan(string rootPath);
}
