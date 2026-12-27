using System.Diagnostics;
using System.IO;
using Microsoft.Win32;
using System.Net.NetworkInformation;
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
    private void Startup_Click(object sender, RoutedEventArgs e) => ShowStartup();
    private void SystemInfo_Click(object sender, RoutedEventArgs e) => ShowSystemInfo();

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
            UpdateHeader("Overview", $"Live snapshot  •  {s.SampledAt:T}");
            OutputBox.Text = "NOVA PC  /  SYSTEM OVERVIEW\r\n" +
                "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\r\n\r\n" +
                $"  CPU UTILIZATION       {s.CpuPercent:0.0}%\r\n" +
                $"  MEMORY IN USE         {s.MemoryPercent}%\r\n" +
                $"  MEMORY USED           {s.UsedMemoryGb:0.00} GB\r\n" +
                $"  INSTALLED RAM         {s.TotalMemoryGb:0.00} GB\r\n" +
                $"  OPERATING SYSTEM      {s.WindowsVersion}\r\n\r\n" +
                "  Select a workspace tool from the left navigation.\r\n\r\n" +
                "  NOVA reports what Windows exposes. It does not apply\r\n  hidden tweaks, terminate processes, or modify settings.";
        }
        catch (Exception ex) { OutputBox.Text = "Could not read system diagnostics.\r\n" + ex.Message; }
    }

    private void ShowMonitor()
    {
        ShowDashboard();
        UpdateHeader("Performance", "CPU and memory utilization snapshot");
        OutputBox.Text = "PERFORMANCE MONITOR\r\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\r\n\r\n" +
            $"  CPU LOAD       {CpuValue.Text}\r\n  RAM LOAD       {MemoryValue.Text}\r\n  RAM CAPACITY   {MemoryDetail.Text}\r\n\r\n" +
            "  Use Refresh to capture a new sample. CPU is sampled\r\n  between readings, so the first value may be 0%.";
    }

    private void ShowProcesses()
    {
        UpdateHeader("Processes", "Read-only process list, sorted by memory usage");
        var lines = new List<string> { "PROCESS                         PID       MEMORY", "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" };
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
        UpdateHeader("Storage", "Capacity and free space on mounted drives");
        var lines = new List<string> { "DRIVE     TOTAL       FREE        USED", "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" };
        foreach (var d in DriveInfo.GetDrives())
        {
            try
            {
                if (!d.IsReady) continue;
                var total = d.TotalSize / 1073741824d;
                var free = d.AvailableFreeSpace / 1073741824d;
                var usedPercent = total > 0 ? (total - free) / total * 100 : 0;
                lines.Add($"{d.Name,-8} {total,7:0.0} GB  {free,7:0.0} GB  {usedPercent,5:0}% used");
            }
            catch { }
        }
        OutputBox.Text = string.Join("\r\n", lines);
    }

    private async Task ShowNetworkAsync()
    {
        UpdateHeader("Network", "Network adapters and connectivity check");
        OutputBox.Text = "Checking network connectivity...";
        var result = await SystemDiagnostics.TestNetworkAsync();
        var lines = new List<string>
        {
            "CONNECTIVITY TEST  /  CLOUDFLARE DNS",
            "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━",
            result.Success ? $"  Ping 1.1.1.1: ONLINE  •  {result.Milliseconds} ms" : "  Ping 1.1.1.1: NO REPLY",
            "",
            "NETWORK ADAPTERS"
        };
        foreach (var adapter in NetworkInterface.GetAllNetworkInterfaces())
        {
            var props = adapter.GetIPProperties();
            var address = props.UnicastAddresses.FirstOrDefault(a => a.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)?.Address.ToString() ?? "No IPv4";
            lines.Add($"  {adapter.Name}");
            lines.Add($"    {adapter.NetworkInterfaceType}  •  {adapter.OperationalStatus}  •  {address}");
        }
        lines.Add("");
        lines.Add("Note: ICMP can be blocked by a firewall. This is not a speed test.");
        OutputBox.Text = string.Join("\r\n", lines);
    }

    private void ShowStartup()
    {
        UpdateHeader("Startup apps", "Read-only view of common Windows startup registry entries");
        var lines = new List<string> { "STARTUP ENTRIES  /  REGISTRY", "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" };
        ReadStartupKey(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Run", "Current user", lines);
        ReadStartupKey(Registry.LocalMachine, @"Software\Microsoft\Windows\CurrentVersion\Run", "All users", lines);
        ReadStartupKey(Registry.LocalMachine, @"Software\WOW6432Node\Microsoft\Windows\CurrentVersion\Run", "32-bit startup entries", lines);
        if (lines.Count == 4) lines.Add("No entries found in the inspected locations.");
        lines.Add("");
        lines.Add("This is a partial inventory. Nothing was disabled or changed.");
        OutputBox.Text = string.Join("\r\n", lines);
    }

    private static void ReadStartupKey(RegistryKey root, string path, string label, List<string> lines)
    {
        try
        {
            using var key = root.OpenSubKey(path, writable: false);
            if (key is null) return;
            lines.Add("");
            lines.Add($"[{label}]");
            foreach (var name in key.GetValueNames())
            {
                var value = key.GetValue(name)?.ToString() ?? "";
                lines.Add($"  {name}");
                lines.Add($"    {value}");
            }
        }
        catch (Exception ex) { lines.Add($"  Could not read {label}: {ex.Message}"); }
    }

    private void ShowSystemInfo()
    {
        var os = Environment.OSVersion;
        var uptime = TimeSpan.FromMilliseconds(Environment.TickCount64);
        UpdateHeader("System information", "Hardware and Windows details exposed by the operating system");
        OutputBox.Text = "SYSTEM PROFILE\r\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\r\n\r\n" +
            $"  COMPUTER NAME       {Environment.MachineName}\r\n" +
            $"  USER               {Environment.UserName}\r\n" +
            $"  OS                 {os.Platform} {os.Version}\r\n" +
            $"  OS BUILD           {os.Version.Build}\r\n" +
            $"  ARCHITECTURE       {(Environment.Is64BitOperatingSystem ? "64-bit" : "32-bit")} OS / {(Environment.Is64BitProcess ? "64-bit" : "32-bit")} app\r\n" +
            $"  PROCESSORS         {Environment.ProcessorCount} logical processors\r\n" +
            $"  .NET RUNTIME       {Environment.Version}\r\n" +
            $"  SYSTEM UPTIME      {uptime.Days}d {uptime.Hours}h {uptime.Minutes}m\r\n\r\n" +
            "  Some hardware details require vendor-specific drivers\r\n  or elevated permissions and are not inferred.";
    }
}
