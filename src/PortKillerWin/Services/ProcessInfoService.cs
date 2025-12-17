using System.Diagnostics;
using System.Management;
using PortKillerWin.Models;

namespace PortKillerWin.Services;

public interface IProcessInfoService
{
    Task EnrichProcessInfoAsync(PortRecord record);
}

public class ProcessInfoService : IProcessInfoService
{
    public async Task EnrichProcessInfoAsync(PortRecord record)
    {
        await Task.Run(() =>
        {
            try
            {
                if (record.Pid <= 0) return;

                var process = Process.GetProcessById(record.Pid);
                record.ProcessName = process.ProcessName;

                try
                {
                    record.ExecutablePath = process.MainModule?.FileName ?? string.Empty;
                }
                catch
                {
                    // Access denied or process exited
                }

                // Try to get command line via WMI
                try
                {
                    using var searcher = new ManagementObjectSearcher(
                        $"SELECT CommandLine, ExecutablePath FROM Win32_Process WHERE ProcessId = {record.Pid}");
                    using var objects = searcher.Get();
                    foreach (ManagementObject obj in objects)
                    {
                        record.CommandLine = obj["CommandLine"]?.ToString() ?? string.Empty;
                        if (string.IsNullOrEmpty(record.ExecutablePath))
                        {
                            record.ExecutablePath = obj["ExecutablePath"]?.ToString() ?? string.Empty;
                        }
                    }
                }
                catch
                {
                    // WMI might fail or access denied
                }
            }
            catch (Exception)
            {
                // Process likely exited or access denied completely
                record.ProcessName = "Unknown/Exited";
            }
        });
    }
}
