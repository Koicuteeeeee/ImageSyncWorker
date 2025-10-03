using ImageSyncWorker.Core.Entities;
using ImageSyncWorker.Core.Interfaces;
using System.IO;

namespace ImageSyncWorker.Infrastructure.FileScanner;

public class FileScanner : IFileScanner
{
    /// <summary>
    /// Quét thư mục, gom nhóm ảnh theo EventId
    /// </summary>
    public IEnumerable<ImageGroup> Scan(string rootPath)
    {
        if (!Directory.Exists(rootPath))
        {
            yield break;
        }

        // Lấy tất cả file .jpeg, .jpg, .png trong thư mục con
        var files = Directory.GetFiles(rootPath, "*.*", SearchOption.AllDirectories)
                             .Where(f => f.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase)
                                      || f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase)
                                      || f.EndsWith(".png", StringComparison.OrdinalIgnoreCase));

        // Gom nhóm ảnh theo EventId
        var groups = new Dictionary<string, ImageGroup>();

        foreach (var file in files)
        {
            // Ví dụ: 20250930120000_Front.jpeg
            var name = Path.GetFileNameWithoutExtension(file);
            if (string.IsNullOrEmpty(name)) continue;

            var parts = name.Split('_', 2);
            if (parts.Length < 2) continue;

            string eventId = parts[0];   // 20250930120000
            string key = parts[1];       // Front, Plate, Overview…

            if (!groups.ContainsKey(eventId))
            {
                groups[eventId] = new ImageGroup
                {
                    EventId = eventId
                };
            }

            groups[eventId].LocalPaths[key] = file;
        }

        foreach (var g in groups.Values)
        {
            yield return g;
        }
    }
}
