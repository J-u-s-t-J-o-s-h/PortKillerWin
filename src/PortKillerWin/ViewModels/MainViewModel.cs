using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Data;
using System.Windows.Threading;
using PortKillerWin.Models;
using PortKillerWin.Services;

namespace PortKillerWin.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly IPortScannerService _scannerService;
    private readonly IProcessInfoService _processInfoService;
    private readonly IKillService _killService;
    private readonly DispatcherTimer _timer;

    private string _searchText = string.Empty;
    private bool _isBusy;
    private string _statusMessage = "Ready";
    private int _refreshIntervalSeconds = 5;

    public ObservableCollection<PortRecord> Ports { get; } = new();
    public ICollectionView PortsView { get; }

    public RelayCommand RefreshCommand { get; }
    public RelayCommand KillCommand { get; }
    public RelayCommand QuitCommand { get; }

    public MainViewModel()
    {
        // Dependency Injection typically handles this, but manual wiring for simplicity here
        _scannerService = new PortScannerService();
        _processInfoService = new ProcessInfoService();
        _killService = new KillService();

        PortsView = CollectionViewSource.GetDefaultView(Ports);
        PortsView.Filter = FilterPorts;

        RefreshCommand = new RelayCommand(async _ => await RefreshAsync());
        KillCommand = new RelayCommand(async param => await KillProcessAsync(param));
        QuitCommand = new RelayCommand(_ => System.Windows.Application.Current.Shutdown());

        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(_refreshIntervalSeconds) };
        _timer.Tick += async (_, __) => await RefreshAsync();
        _timer.Start();

        // Initial Load
        _ = RefreshAsync();
    }

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (_searchText != value)
            {
                _searchText = value;
                OnPropertyChanged();
                PortsView.Refresh();
            }
        }
    }

    public bool IsBusy
    {
        get => _isBusy;
        set { _isBusy = value; OnPropertyChanged(); }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set { _statusMessage = value; OnPropertyChanged(); }
    }

    private bool FilterPorts(object item)
    {
        if (item is not PortRecord port) return false;
        if (string.IsNullOrWhiteSpace(SearchText)) return true;

        return port.Port.ToString().Contains(SearchText) ||
               (port.ProcessName?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false) ||
               (port.Pid.ToString().Contains(SearchText));
    }

    private async Task RefreshAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            StatusMessage = "Scanning ports...";

            var scanResults = await _scannerService.ScanPortsAsync();

            // Sync logic to avoid flicker
            
            // 1. Identify items to remove
            var toRemove = new List<PortRecord>();
            foreach (var existing in Ports)
            {
                if (!scanResults.Any(r => r.Port == existing.Port && r.Pid == existing.Pid))
                {
                    toRemove.Add(existing);
                }
            }

            // 2. Identify items to add
            var toAdd = new List<PortRecord>();
            foreach (var record in scanResults)
            {
                if (!Ports.Any(p => p.Port == record.Port && p.Pid == record.Pid))
                {
                    toAdd.Add(record);
                }
            }

            // Apply changes on UI thread
            foreach (var item in toRemove)
            {
                Ports.Remove(item);
            }

            foreach (var item in toAdd)
            {
                Ports.Add(item);
                // Enrich new items
                _ = _processInfoService.EnrichProcessInfoAsync(item).ContinueWith(t => 
                {
                    // Since the Model doesn't implement INotifyPropertyChanged for individual properties,
                    // we might need to force a refresh if we want the data to appear instantly after enrichment.
                    // However, for now, just letting it populate is better than full flicker.
                    // Ideally PortRecord should implement INOtifyPropertyChanged.
                });
            }

            StatusMessage = $"Found {Ports.Count} listening ports.";
            
            // Re-trigger enrichment for "Unknown" processes periodically?
            // Or just leave as is. The main goal is to stop the flashing.
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task KillProcessAsync(object? parameter)
    {
        if (parameter is not PortRecord record) return;

        var result = System.Windows.MessageBox.Show(
            $"Are you sure you want to kill process '{record.ProcessName}' (PID: {record.Pid})?",
            "Confirm Kill",
            System.Windows.MessageBoxButton.YesNo,
            System.Windows.MessageBoxImage.Warning);

        if (result == System.Windows.MessageBoxResult.Yes)
        {
            bool success = await _killService.KillProcessAsync(record.Pid);
            if (success)
            {
                StatusMessage = $"Killed PID {record.Pid}";
                await RefreshAsync();
            }
            else
            {
                System.Windows.MessageBox.Show("Failed to kill process. Access might be denied (try running as Admin).", "Error", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
