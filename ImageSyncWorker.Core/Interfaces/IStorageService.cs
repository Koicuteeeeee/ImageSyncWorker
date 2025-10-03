namespace ImageSyncWorker.Core.Interfaces;

public interface IStorageService
{
    /// <summary>
    /// Upload file từ local lên storage, trả về URL
    /// </summary>
    Task<string> UploadAsync(string localFilePath, string relativePath);
}
