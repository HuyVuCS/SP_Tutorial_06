using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.IO;

public class Worker : BackgroundService
{
    private FileSystemWatcher _watcher;
    private RegistryConfig _config;
    private FileProcessor _processor;
    
    private readonly ILogger<Worker> _logger;

    public Worker(ILogger<Worker> logger)
    {
        _logger = logger;
    }

    // Phương thức được gọi khi service bắt đầu chạy
    public override Task StartAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Service da khoi dong luc: {time}", DateTimeOffset.Now);
        return base.StartAsync(cancellationToken);
    }

    // --------------------------------
    // Question1
    // protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    // {
    //     while (!stoppingToken.IsCancellationRequested)
    //     {
    //         _logger.LogInformation("Dang kiem tra thu muc giao dich luc: {time}", DateTimeOffset.Now);

    //         await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
    //     }
    // }

    // --------------------------------
    // Question2
    // protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    // {
    //     var config = RegistryConfig.LoadConfig(_logger);
    //     if (config == null)
    //     {
    //         _logger.LogError("Dung service do loi cau hinh");
    //         return;
    //     }
        
    //     while (!stoppingToken.IsCancellationRequested)
    //     {
    //         _logger.LogInformation("Dang xu ly thu muc: {folder}", config.InputFolder);
            
    //         await Task.Delay(TimeSpan.FromSeconds(config.IntervalSeconds), stoppingToken);
    //     }
    // }
    // --------------------------------
    // Question3
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _config = RegistryConfig.LoadConfig(_logger);
        
        if (!Directory.Exists(_config.InputFolder))
        {
            Directory.CreateDirectory(_config.InputFolder);
            _logger.LogInformation("Da tao thu muc Input: {folder}", _config.InputFolder);
        }
        
        if (!Directory.Exists(_config.ProcessedFolder))
        {
            Directory.CreateDirectory(_config.ProcessedFolder);
            _logger.LogInformation("Da tao thu muc Processed: {folder}", _config.ProcessedFolder);
        }

        _processor = new FileProcessor(_config.ProcessedFolder, _logger);
        
        KhoiTaoWatcher();
        
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    private void KhoiTaoWatcher()
    {
        _watcher = new FileSystemWatcher
        {
            Path = _config.InputFolder,
            Filter = "*.json",
            EnableRaisingEvents = true
        };
        
        _watcher.Created += OnFileCreated;
        
        _logger.LogInformation("Dang theo doi thu muc: {folder}", _config.InputFolder);
    }

    private void OnFileCreated(object sender, FileSystemEventArgs e)
    {
        _logger.LogInformation("Phat hien file moi: {file}", e.FullPath);
        
        _processor.ProcessFile(e.FullPath);
    }

    // Phương thức được gọi khi service dừng
    public override Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Service da dung luc: {time}", DateTimeOffset.Now);
        return base.StopAsync(cancellationToken);
    }
}