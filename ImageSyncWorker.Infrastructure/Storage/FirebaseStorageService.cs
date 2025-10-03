using Google.Apis.Auth.OAuth2;
using Google.Cloud.Storage.V1;
using ImageSyncWorker.Core.Interfaces;

namespace ImageSyncWorker.Infrastructure.Storage;

public class FirebaseStorageService : IStorageService
{
    private readonly string _bucket;
    private readonly string _rootPath;
    private readonly string _credentialsPath;

    public FirebaseStorageService(string bucket, string rootPath, string credentialsPath)
    {
        _bucket = bucket.TrimEnd('/', '\\'); // gọn gàng
        _rootPath = rootPath.TrimEnd('/', '\\');
        _credentialsPath = credentialsPath;
    }

    public async Task<string> UploadAsync(string localFilePath, string relativePath)
    {
        if (!File.Exists(localFilePath))
            throw new FileNotFoundException("Không tìm thấy file", localFilePath);

        var credential = GoogleCredential.FromFile(_credentialsPath);
        var storage = await StorageClient.CreateAsync(credential);

        // Nếu relativePath đã chứa rootPath thì cắt bỏ rootPath đi
        var cleanRelativePath = relativePath.StartsWith(_rootPath, StringComparison.OrdinalIgnoreCase)
            ? relativePath.Substring(_rootPath.Length).TrimStart('/', '\\')
            : relativePath;

        var objectName = $"{_rootPath}/{cleanRelativePath}".Replace("\\", "/");

        using var fileStream = File.OpenRead(localFilePath);
        await storage.UploadObjectAsync(_bucket, objectName, null, fileStream);

        return $"https://storage.googleapis.com/{_bucket}/{objectName}";
    }
}
