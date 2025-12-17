using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PortKillerWin.Models;

public class PortRecord : INotifyPropertyChanged
{
    private string _processName = string.Empty;
    private string _executablePath = string.Empty;
    private string _commandLine = string.Empty;

    public string LocalAddress { get; set; } = string.Empty;
    public int Port { get; set; }
    public int Pid { get; set; }
    public string Protocol { get; set; } = string.Empty;

    public string ProcessName
    {
        get => _processName;
        set { _processName = value; OnPropertyChanged(); }
    }

    public string ExecutablePath
    {
        get => _executablePath;
        set { _executablePath = value; OnPropertyChanged(); }
    }

    public string CommandLine
    {
        get => _commandLine;
        set { _commandLine = value; OnPropertyChanged(); }
    }
    
    // UI Helpers
    public string DisplayAddress => $"{LocalAddress}:{Port}";

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
