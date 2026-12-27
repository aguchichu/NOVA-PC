using System.Diagnostics;
using System.IO;
using Microsoft.Win32;
using System.Net.NetworkInformation;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using Nova.System;

namespace NOVA;

public partial class MainWindow : Window
{
    private static readonly Brush Gold = new SolidColorBrush(Color.FromRgb(218, 177, 76));
    private static readonly Brush Muted = new SolidColorBrush(Color.FromRgb(139, 139, 145));
    private static readonly Brush Panel = new SolidColorBrush(Color.FromRgb(14, 15, 19));
    private static readonly Brush Track = new SolidColorBrush(Color.FromRgb(39, 39, 43));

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

    private void ClearOutput() => OutputPanel.Children.Clear();

    private void AddSection(string title, string? subtitle = null)
    {
        var block = new StackPanel { Margin = new Thickness(0, 8, 0, 14) };
        block.Children.Add(new TextBlock
        {
            Text = title.ToUpperInvariant(), FontSize = 11, FontWeight = FontWeights.Bold,
            Foreground = Gold, Margin = new Thickness(0, 0, 0, 5)
        });
        if (!string.IsNullOrWhiteSpace(subtitle))
            block.Children.Add(new TextBlock
            {
                Text = subtitle, FontSize = 11, Foreground = Muted,
                TextWrapping = TextWrapping.Wrap
            });
        OutputPanel.Children.Add(block);
    }

    private void AddInfo(string label, string value)
    {
        var row = new Grid { Margin = new Thickness(0, 5, 0, 5) };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(175) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.Children.Add(new TextBlock { Text = label, FontSize = 12, Foreground = Muted, VerticalAlignment = VerticalAlignment.Center });
        var valueText = new TextBlock { Text = value, FontSize = 12, Foreground = Brushes.WhiteSmoke, TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center };
        Grid.SetColumn(valueText, 1);
        row.Children.Add(valueText);
        OutputPanel.Children.Add(row);
    }

    private void AddMetric(string label, string value, string detail, double? percent = null)
    {
        var card = new Border
        {
            Background = Panel, BorderBrush = new SolidColorBrush(Color.FromRgb(43, 39, 30)),
            BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(9),
            Padding = new Thickness(15, 12, 15, 13), Margin = new Thickness(0, 0, 10, 10)
        };
        var content = new StackPanel();
        content.Children.Add(new TextBlock { Text = label.ToUpperInvariant(), FontSize = 9, FontWeight = FontWeights.Bold, Foreground = Muted });
        content.Children.Add(new TextBlock { Text = value, FontSize = 24, FontWeight = FontWeights.SemiBold, Foreground = Gold, Margin = new Thickness(0, 5, 0, 1) });
        content.Children.Add(new TextBlock { Text = detail, FontSize = 10, Foreground = Muted, TextWrapping = TextWrapping.Wrap });
        if (percent.HasValue)
        {
            var bar = new Grid { Height = 5, Margin = new Thickness(0, 10, 0, 0), ClipToBounds = true };
            bar.Children.Add(new Border { Background = Track, CornerRadius = new CornerRadius(3) });
            bar.Children.Add(new Border
            {
                Background = Gold, CornerRadius = new CornerRadius(3),
                HorizontalAlignment = HorizontalAlignment.Left,
                Width = Math.Max(0, Math.Min(100, percent.Value)) / 100 * 240
            });
            content.Children.Add(bar);
        }
        card.Child = content;
        OutputPanel.Children.Add(card);
    }

    private void AddCard(string title, string description, params (string Label, string Value)[] details)
    {
        var card = new Border
        {
            Background = Panel, BorderBrush = new SolidColorBrush(Color.FromRgb(40, 39, 36)),
            BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(9),
            Padding = new Thickness(15), Margin = new Thickness(0, 0, 0, 9)
        };
        var stack = new StackPanel();
        stack.Children.Add(new TextBlock { Text = title, FontSize = 13, FontWeight = FontWeights.SemiBold, Foreground = Brushes.WhiteSmoke, TextWrapping = TextWrapping.Wrap });
        if (!string.IsNullOrWhiteSpace(description))
            stack.Children.Add(new TextBlock { Text = description, FontSize = 10, Foreground = Muted, Margin = new Thickness(0, 3, 0, 8), TextWrapping = TextWrapping.Wrap });
        foreach (var item in details)
        {
            var line = new TextBlock { FontSize = 11, Margin = new Thickness(0, 2, 0, 2), TextWrapping = TextWrapping.Wrap };
            line.Inlines.Add(new System.Windows.Documents.Run(item.Label + "  ") { Foreground = Muted });
            line.Inlines.Add(new System.Windows.Documents.Run(item.Value) { Foreground = Brushes.WhiteSmoke });
            stack.Children.Add(line);
        }
        card.Child = stack;
        OutputPanel.Children.Add(card);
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
            ClearOutput();
            AddSection("System health", "Resumen de los recursos principales de tu equipo.");
            AddMetric("Procesador", $"{s.CpuPercent:0.0}%", "Uso actual del CPU", s.CpuPercent);
            AddMetric("Memoria RAM", $"{s.MemoryPercent}%", $"{s.UsedMemoryGb:0.00} GB utilizados de {s.TotalMemoryGb:0.00} GB", s.MemoryPercent);
            AddCard("Windows", s.WindowsName, ("Versión", s.WindowsVersion), ("Estado", "Información proporcionada por Windows"));
            AddSection("Acerca de estas mediciones");
            AddInfo("Tipo de análisis", "Lectura local, sin modificar el sistema.");
            AddInfo("Actualización", "Pulsa Refresh para tomar una nueva muestra.");
            AddInfo("Privacidad", "Los datos se consultan en este equipo.");
        }
        catch (Exception ex)
        {
            ClearOutput();
            AddCard("No se pudieron leer los diagnósticos", ex.Message);
        }
    }

    private void ShowMonitor()
    {
        ShowDashboard();
        UpdateHeader("Performance", "CPU y memoria en una vista clara");
        ClearOutput();
        AddSection("Rendimiento actual", "Valores de la última muestra disponible.");
        AddMetric("Carga del procesador", CpuValue.Text, "Porcentaje de utilización", ParsePercent(CpuValue.Text));
        AddMetric("Memoria en uso", MemoryValue.Text, MemoryDetail.Text, ParsePercent(MemoryValue.Text));
        AddCard("Cómo interpretar estos datos", "Son mediciones instantáneas. No representan un diagnóstico de fallos ni una puntuación global del equipo.");
        AddInfo("Muestreo de CPU", "La primera lectura puede ser aproximada porque se calcula entre dos muestras.");
    }

    private static double ParsePercent(string value) =>
        double.TryParse(value.Replace("%", "").Replace(',', '.'), System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out var parsed) ? parsed : 0;

    private void ShowProcesses()
    {
        UpdateHeader("Processes", "Procesos activos ordenados por memoria utilizada");
        ClearOutput();
        AddSection("Actividad de procesos", "Vista de solo lectura. Se muestran hasta 100 procesos.");
        foreach (var p in SystemDiagnostics.GetProcesses().Take(100))
        {
            try
            {
                var memory = p.WorkingSet64 / 1024d / 1024d;
                AddCard(p.ProcessName, $"PID {p.Id}", ("Memoria", $"{memory:0.0} MB"));
            }
            catch { AddCard(p.ProcessName, $"PID {p.Id}", ("Memoria", "Acceso restringido")); }
            finally { p.Dispose(); }
        }
    }

    private void ShowStorage()
    {
        UpdateHeader("Storage", "Capacidad y espacio disponible en las unidades");
        ClearOutput();
        AddSection("Unidades detectadas", "Solo se muestran unidades montadas y listas.");
        foreach (var d in DriveInfo.GetDrives())
        {
            try
            {
                if (!d.IsReady) continue;
                var total = d.TotalSize / 1073741824d;
                var free = d.AvailableFreeSpace / 1073741824d;
                var used = total > 0 ? (total - free) / total * 100 : 0;
                AddMetric(d.Name, $"{used:0}% usado", $"{total - free:0.0} GB ocupados · {free:0.0} GB libres de {total:0.0} GB", used);
            }
            catch { }
        }
    }

    private async Task ShowNetworkAsync()
    {
        UpdateHeader("Network", "Conectividad y adaptadores de red");
        ClearOutput();
        AddSection("Prueba de conectividad", "Comprobación ICMP hacia 1.1.1.1.");
        AddCard("Comprobando conexión…", "Esperando respuesta de la red.");
        var result = await SystemDiagnostics.TestNetworkAsync();
        ClearOutput();
        AddSection("Estado de conexión");
        AddMetric("Conectividad", result.Success ? "Con respuesta" : "Sin respuesta",
            result.Success ? $"Respuesta recibida en {result.Milliseconds} ms" : "No se recibió respuesta ICMP. La red o el firewall podrían bloquearla.");
        AddSection("Adaptadores de red");
        foreach (var adapter in NetworkInterface.GetAllNetworkInterfaces())
        {
            var props = adapter.GetIPProperties();
            var address = props.UnicastAddresses.FirstOrDefault(a => a.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)?.Address.ToString() ?? "Sin IPv4";
            AddCard(adapter.Name, adapter.NetworkInterfaceType.ToString(),
                ("Estado", adapter.OperationalStatus.ToString()), ("Dirección IPv4", address));
        }
        AddInfo("Nota", "Esta comprobación no mide la velocidad de Internet.");
    }

    private void ShowStartup()
    {
        UpdateHeader("Startup apps", "Entradas comunes de inicio de Windows");
        ClearOutput();
        AddSection("Aplicaciones de inicio", "Inventario parcial de ubicaciones habituales del Registro. No se modifica nada.");
        var count = ReadStartupKey(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Run", "Usuario actual");
        count += ReadStartupKey(Registry.LocalMachine, @"Software\Microsoft\Windows\CurrentVersion\Run", "Todos los usuarios");
        count += ReadStartupKey(Registry.LocalMachine, @"Software\WOW6432Node\Microsoft\Windows\CurrentVersion\Run", "Entradas de 32 bits");
        if (count == 0) AddCard("No se encontraron entradas", "No había elementos en las ubicaciones inspeccionadas.");
    }

    private int ReadStartupKey(RegistryKey root, string path, string label)
    {
        var count = 0;
        try
        {
            using var key = root.OpenSubKey(path, writable: false);
            if (key is null) return 0;
            foreach (var name in key.GetValueNames())
            {
                count++;
                AddCard(name, label, ("Comando", key.GetValue(name)?.ToString() ?? "Sin datos"));
            }
        }
        catch (Exception ex) { AddCard(label, "No se pudo leer esta ubicación", ("Detalle", ex.Message)); }
        return count;
    }

    private void ShowSystemInfo()
    {
        var os = Environment.OSVersion;
        var uptime = TimeSpan.FromMilliseconds(Environment.TickCount64);
        UpdateHeader("System information", "Detalles de Windows y del entorno de ejecución");
        ClearOutput();
        AddSection("Equipo");
        AddInfo("Nombre del equipo", Environment.MachineName);
        AddInfo("Sistema operativo", $"{os.Platform} {os.Version}");
        AddInfo("Compilación", os.Version.Build.ToString());
        AddInfo("Arquitectura", $"{(Environment.Is64BitOperatingSystem ? "64-bit" : "32-bit")} Windows / {(Environment.Is64BitProcess ? "64-bit" : "32-bit")} NOVA");
        AddInfo("Procesadores lógicos", Environment.ProcessorCount.ToString());
        AddInfo(".NET Runtime", Environment.Version.ToString());
        AddInfo("Tiempo encendido", $"{uptime.Days} días, {uptime.Hours} h, {uptime.Minutes} min");
        AddSection("Privacidad y precisión");
        AddCard("Datos del sistema", "Algunos detalles de hardware requieren controladores específicos o permisos elevados. NOVA no inventa valores que Windows no expone.");
    }
}
