using System.Diagnostics;
using System.IO;
using System.Windows;
using Nova.System;

namespace NOVA;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Loaded += (_, _) => ShowDashboard();
    }

    private void Refresh_Click(object sender, RoutedEventArgs e) => ShowDashboard();
    private void Dashboard_Click(object sender, RoutedEventArgs e) => ShowDashboard();
    private void Monitor_Click(object sender, RoutedEventArgs e) => ShowMonitor();
    private void Processes_Click(object sender, RoutedEventArgs e) => ShowProcesses();
    private void Storage_Click(object sender, RoutedEventArgs e) => ShowStorage();
    private async void Network_Click(object sender, RoutedEventArgs e) => await ShowNetworkAsync();

    private void UpdateHeader(string title, string subtitle)
    {
        PageTitle.Text = title;
        SectionTitle.Text = title;
        SectionSubtitle.Text = subtitle;
    }

    private void ShowDashboard()
    {
        try
        {
            var s = SystemDiagnostics.Capture();
            CpuValue.Text = $"{s.CpuPercent:0.0}%";
            MemoryValue.Text = $"{s.MemoryPercent}%";
            MemoryDetail.Text = $"{s.UsedMemoryGb:0.0} / {s.TotalMemoryGb:0.0} GB";
            WindowsValue.Text = s.WindowsName;
            BuildValue.Text = $"Version {s.WindowsVersion}";
            UpdateHeader("Dashboard", $"Updated {s.SampledAt:T}");
            OutputBox.Text = "NOVA PC SYSTEM OVERVIEW\r\n" +
                "────────────────────────────────────────\r\n" +
                $"CPU usage       {s.CpuPercent:0.0}%\r\n" +
                $"Memory usage    {s.MemoryPercent}%\r\n" +
                $"Memory in use   {s.UsedMemoryGb:0.00} GB\r\n" +
                $"Physical RAM    {s.TotalMemoryGb:0.00} GB\r\n" +
                $"Windows         {s.WindowsVersion}\r\n\r\n" +
                "All values are read from Windows APIs. No changes were made to your system.";
        }
        catch (Exception ex) { OutputBox.Text = "Could not read system diagnostics.\r\n" + ex.Message; }
    }

    private void ShowMonitor()
    {
        ShowDashboard();
        UpdateHeader("Monitor", "Current CPU and memory snapshot");
        OutputBox.Text = "CPU and memory are shown in the summary cards above.\r\nPress Refresh to capture a new sample.";
    }

    private void ShowProcesses()
    {
        UpdateHeader("Processes", "Read-only process list, sorted by memory usage");
        var lines = new List<string> { "PROCESS                         PID       MEMORY", "────────────────────────────────────────────────────" };
        foreach (var p in SystemDiagnostics.GetProcesses().Take(100))
        {
            try { lines.Add($"{p.ProcessName,-30} {p.Id,7}   {p.WorkingSet64 / 1024d / 1024d,8:0.0} MB"); }
            catch { lines.Add($"{p.ProcessName,-30} {p.Id,7}   access restricted"); }
            finally { p.Dispose(); }
        }
        OutputBox.Text = string.Join("\r\n", lines);
    }

    private void ShowStorage()
    {
        UpdateHeader("Storage", "Available capacity for mounted drives");
        var lines = new List<string> { "DRIVE     TOTAL       FREE        USED", "────────────────────────────────────────" };
        foreach (var d in DriveInfo.GetDrives())
        {
            try
            {
                if (!d.IsReady) continue;
                var total = d.TotalSize / 1073741824d;
                var free = d.AvailableFreeSpace / 1073741824d;
                lines.Add($"{d.Name,-8} {total,7:0.0} GB  {free,7:0.0} GB  {total-free,7:0.0} GB");
            }
            catch { }
        }
        OutputBox.Text = string.Join("\r\n", lines);
    }

    private async Task ShowNetworkAsync()
    {
        UpdateHeader("Network", "Connectivity test to Cloudflare DNS (1.1.1.1)");
        OutputBox.Text = "Testing network connectivity...";
        var result = await SystemDiagnostics.TestNetworkAsync();
        OutputBox.Text = result.Success
            ? $"NETWORK TEST: SUCCESS\r\nHost: 1.1.1.1\r\nRound-trip: {result.Milliseconds} ms\r\n\r\nThis is a basic ICMP connectivity check, not a full internet speed test."
            : $"NETWORK TEST: FAILED\r\nHost: 1.1.1.1\r\nElapsed: {result.Milliseconds} ms\r\n\r\nICMP may be blocked by the network or firewall.";
    }
}
