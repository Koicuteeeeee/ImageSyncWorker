using System;
using System.IO;
using System.Threading.Tasks;
using Firebase.Storage;
using Google.Apis.Auth.OAuth2;

class Program
{
    static async Task Main(string[] args)
    {
        // Config thật
        var bucket = "upload-image-services.appspot.com"; // Bucket name thật
        var rootPath = "Plate/Images/Captures";
        var credentialsPath = @"C:\Users\Az09.Team\Desktop\upload-image-services.json";

        // File ảnh local cần upload (test 1 file bất kỳ)
        var localFile = @"C:\Users\Az09.Team\Desktop\SampleImages\2025M9d30\20250930170236_Front.jpeg";
        if (!File.Exists(localFile))
        {
            Console.WriteLine("❌ Không tìm thấy file test: " + localFile);
            return;
        }

        // Load credentials từ JSON
        var googleCredential = GoogleCredential.FromFile(credentialsPath)
            .CreateScoped("https://www.googleapis.com/auth/devstorage.full_control");

        var token = await googleCredential.UnderlyingCredential.GetAccessTokenForRequestAsync();

        using var stream = File.OpenRead(localFile);

        // Tạo đường dẫn trong bucket
        var parentFolder = Path.GetFileName(Path.GetDirectoryName(localFile));
        var fileName = Path.GetFileName(localFile);

        // Upload vào Firebase theo cấu trúc tương tự
        var relativePath = $"{rootPath}/{parentFolder}/{fileName}".Replace("\\", "/");

        Console.WriteLine("⏳ Đang upload lên Firebase...");

        var task = new FirebaseStorage(
            bucket,
            new FirebaseStorageOptions
            {
                AuthTokenAsyncFactory = () => Task.FromResult(token),
                ThrowOnCancel = true
            })
            .Child(relativePath)
            .PutAsync(stream);

        var downloadUrl = await task;
        Console.WriteLine("✅ Upload thành công!");
        Console.WriteLine("URL: " + downloadUrl);
    }
}
