using Dapper;
using ImageSyncWorker.Core.Entities;
using ImageSyncWorker.Core.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Net.Sockets;


namespace ImageSyncWorker.Infrastructure.Persistence;

public class ImageLogRepository : IImageLogRepository
{
    private readonly DatabaseConfig _config;
    private readonly ILogger<ImageLogRepository> _logger;

    public ImageLogRepository(DatabaseConfig config, ILogger<ImageLogRepository> logger)
    {
        _config = config;
        _logger = logger;
    }

    public async Task<bool> ExistsAsync(string eventId)
    {
        var sql = $"SELECT COUNT(1) FROM {_config.TableName} WHERE {_config.EventIdColumn} = @EventId";

        using var conn = new SqlConnection(_config.ConnectionString);
        var count = await conn.ExecuteScalarAsync<int>(sql, new { EventId = eventId });
        return count > 0;
    }

    /// <summary>
    /// Thêm mới event vào DB với trạng thái upload
    /// </summary>
    public async Task InsertEventAsync(ImageGroup group, string? status = null)
    {
        // Build danh sách cột
        var columns = new List<string> { _config.EventIdColumn };
        columns.AddRange(_config.ImageColumns);
        columns.AddRange(_config.LocalPathColumns);

        if (!string.IsNullOrEmpty(_config.StatusColumn))
        {
            columns.Add(_config.StatusColumn);
        }

        // Build VALUES
        var values = columns.Select(c => "@" + c);
        var sql = $"INSERT INTO {_config.TableName} ({string.Join(", ", columns)}) VALUES ({string.Join(", ", values)})";

        // Chuẩn bị parameters
        var parameters = new DynamicParameters();
        parameters.Add(_config.EventIdColumn, group.EventId);

        foreach (var col in _config.ImageColumns)
        {
            var key = ExtractKey(col); // FrontImageUrl → Front
            group.StorageUrls.TryGetValue(key, out string? url);
            parameters.Add(col, url);
        }

        foreach (var col in _config.LocalPathColumns)
        {
            var key = ExtractKey(col.Replace("Local", "")); // LocalFrontPath → Front
           
            group.LocalPaths.TryGetValue(key, out string? localPath);
            parameters.Add(col, localPath);
        }

        if (!string.IsNullOrEmpty(_config.StatusColumn))
        {
            parameters.Add(_config.StatusColumn, status ?? _config.DefaultStatus);
        }

        using var conn = new SqlConnection(_config.ConnectionString);
        await conn.ExecuteAsync(sql, parameters);
    }

    /// <summary>
    /// Helper: lấy key từ tên cột (ví dụ FrontImageUrl → Front)
    /// </summary>
    private string ExtractKey(string columnName)
    {
        if (columnName.StartsWith("Local"))
        {
            columnName = columnName.Substring(5); // bỏ "Local"
        }

        if (columnName.EndsWith("ImageUrl"))
        {
            return columnName.Replace("ImageUrl", "");
        }
        if (columnName.EndsWith("Path"))
        {
            return columnName.Replace("Path", "");
        }

        return columnName;
    }

    public static class NetworkHelper
    {
        public static string GetLocalIpAddress()
        {
            foreach (var ip in Dns.GetHostEntry(Dns.GetHostName()).AddressList)
                if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                    return ip.ToString();
            return "127.0.0.1";
        }
    }
}


