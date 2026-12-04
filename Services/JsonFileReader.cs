using System.IO;
using System.Text.Json;

namespace NodeDash.Services
{
    public class JsonFileReader
    {
        private static readonly JsonSerializerOptions _options = new()
        {
            PropertyNameCaseInsensitive = true
        };
        public static async Task<T?> ReadJsonAsync<T>(string filePath)
        {
            if (!File.Exists(filePath))
                return default;
            try
            {
                await using
                var stream = new FileStream(
                  filePath,
                  FileMode.Open,
                  FileAccess.Read,
                  FileShare.ReadWrite,
                  bufferSize: 4096,
                  useAsync: true);
                return await JsonSerializer.DeserializeAsync<T>(stream, _options);
            }
            catch (IOException)
            {
                return default;
            }
            catch (JsonException)
            {
                return default;
            }
            catch (Exception)
            {
                return default;
            }

        }
    }
}