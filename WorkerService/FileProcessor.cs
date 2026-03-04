using System.Collections.Concurrent;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

public class FileProcessor
{
    private readonly string _processedFolder;
    private readonly ILogger _logger;

    // Danh sach file dang xu ly de tranh double processing
    private ConcurrentDictionary<string, bool> _processingFiles = new();

    // Gioi han so file xu ly dong thoi
    private SemaphoreSlim _semaphore = new SemaphoreSlim(3);

    public FileProcessor(string processedFolder, ILogger logger)
    {
        _processedFolder = processedFolder;
        _logger = logger;
    }

    public void ProcessFile(string filePath)
    {
        // Neu file da duoc xu ly thi bo qua
        if (!_processingFiles.TryAdd(filePath, true))
        {
            _logger.LogInformation("File da dang duoc xu ly: {file}", filePath);
            return;
        }

        Task.Run(() => XuLyFileAsync(filePath));
    }

    private async Task XuLyFileAsync(string filePath)
    {
        await _semaphore.WaitAsync();

        try
        {
            _logger.LogInformation("Bat dau xu ly file: {file}", filePath);

            // Cho file ghi xong
            await Task.Delay(500);

            // Doc noi dung file
            string content = await File.ReadAllTextAsync(filePath);
            _logger.LogInformation("Noi dung file: {content}", content);

            // Gia lap xu ly nghiep vu
            await Task.Delay(2000);

            // Di chuyen file sang thu muc Processed
            string fileName = Path.GetFileName(filePath);
            string destPath = Path.Combine(_processedFolder, fileName);

            File.Move(filePath, destPath);

            _logger.LogInformation("Da xu ly xong va chuyen file sang: {dest}", destPath);
        }
        catch (Exception ex)
        {
            _logger.LogError("Loi khi xu ly file {file}: {msg}", filePath, ex.Message);
        }
        finally
        {
            _processingFiles.TryRemove(filePath, out _);
            _semaphore.Release();
        }
    }
}