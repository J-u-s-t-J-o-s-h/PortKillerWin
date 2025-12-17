using System.Diagnostics;

namespace PortKillerWin.Services;

public interface IKillService
{
    Task<bool> KillProcessAsync(int pid);
}

public class KillService : IKillService
{
    public async Task<bool> KillProcessAsync(int pid)
    {
        return await Task.Run(() =>
        {
            try
            {
                // Try simple Process.Kill first
                var process = Process.GetProcessById(pid);
                process.Kill(true); // tree kill
                process.WaitForExit(1000);
                return true;
            }
            catch (Exception)
            {
                // Fallback to taskkill /F
                try
                {
                    var startInfo = new ProcessStartInfo
                    {
                        FileName = "taskkill",
                        Arguments = $"/F /PID {pid} /T",
                        CreateNoWindow = true,
                        UseShellExecute = false
                    };
                    var proc = Process.Start(startInfo);
                    proc?.WaitForExit(2000);
                    return proc?.ExitCode == 0;
                }
                catch
                {
                    return false;
                }
            }
        });
    }
}
