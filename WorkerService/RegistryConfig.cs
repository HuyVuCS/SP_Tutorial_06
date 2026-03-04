using Microsoft.Win32;
using Microsoft.Extensions.Logging;
using System;

public class RegistryConfig
{
    public string InputFolder { get; set; }
    public string ProcessedFolder { get; set; }
    public int IntervalSeconds { get; set; }

    public static RegistryConfig LoadConfig(ILogger logger)
    {
        // Mo khoa registry HKLM\Software\TradingService
        RegistryKey key = Registry.LocalMachine.OpenSubKey("Software\\TradingService");

        // Neu khong ton tai khoa
        if (key == null)
        {
            logger.LogError("Khong tim thay khoa registry TradingService");
            return null;
        }

        // Doc gia tri
        string input = key.GetValue("InputFolder") as string;
        string processed = key.GetValue("ProcessedFolder") as string;
        object intervalObj = key.GetValue("IntervalSeconds");

        // Kiem tra du lieu hop le
        if (string.IsNullOrWhiteSpace(input) ||
            string.IsNullOrWhiteSpace(processed) ||
            intervalObj == null)
        {
            logger.LogError("Gia tri registry khong hop le");
            return null;
        }

        int interval;

        try
        {
            interval = Convert.ToInt32(intervalObj);
        }
        catch
        {
            logger.LogError("IntervalSeconds khong dung dinh dang so");
            return null;
        }

        if (interval <= 0)
        {
            logger.LogError("IntervalSeconds phai lon hon 0");
            return null;
        }

        return new RegistryConfig
        {
            InputFolder = input,
            ProcessedFolder = processed,
            IntervalSeconds = interval
        };
    }
}