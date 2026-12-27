using System.Diagnostics;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using Nova.Core;

namespace Nova.System;

public static class SystemDiagnostics
{
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
    private class MemoryStatus
    {
        public uint Length = (uint)Marshal.SizeOf<MemoryStatus>();
        public uint MemoryLoad;
        public ulong TotalPhysical;
        public ulong AvailablePhysical;
        public ulong TotalPageFile;
        public ulong AvailablePageFile;
        public ulong TotalVirtual;
        public ulong AvailableVirtual;
        public ulong AvailableExtendedVirtual;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GlobalMemoryStatusEx([In, Out] MemoryStatus buffer);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GetSystemTimes(out long idle, out long kernel, out long user);

    private static long _lastIdle, _lastKernel, _lastUser;
    private static bool _hasCpuSample;

    public static DiagnosticsSnapshot Capture()
    {
        var cpu = ReadCpu();
        var memory = new MemoryStatus();
        if (!GlobalMemoryStatusEx(memory))
            throw new InvalidOperationException("Windows could not provide memory statistics.");

        var totalGb = memory.TotalPhysical / 1024d / 1024d / 1024d;
        var usedGb = (memory.TotalPhysical - memory.AvailablePhysical) / 1024d / 1024d / 1024d;
        var version = Environment.OSVersion.Version;
        return new DiagnosticsSnapshot(
            cpu, memory.MemoryLoad, usedGb, totalGb,
            "Windows", $"{version.Major}.{version.Minor} (build {version.Build})", DateTime.Now);
    }

    private static double ReadCpu()
    {
        if (!GetSystemTimes(out var idle, out var kernel, out var user))
            return 0;

        if (!_hasCpuSample)
        {
            _lastIdle = idle; _lastKernel = kernel; _lastUser = user;
            _hasCpuSample = true;
            return 0;
        }

        var idleDelta = idle - _lastIdle;
        var totalDelta = (kernel - _lastKernel) + (user - _lastUser);
        _lastIdle = idle; _lastKernel = kernel; _lastUser = user;
        if (totalDelta <= 0) return 0;
        return Math.Clamp(100d * (totalDelta - idleDelta) / totalDelta, 0, 100);
    }

    public static IReadOnlyList<Process> GetProcesses() =>
        Process.GetProcesses()
            .OrderByDescending(p => { try { return p.WorkingSet64; } catch { return 0; } })
            .ToArray();

    public static (long TotalBytes, long FreeBytes) GetDriveSpace(string driveName)
    {
        var drive = new DriveInfo(driveName);
        if (!drive.IsReady) throw new IOException($"Drive {driveName} is not ready.");
        return (drive.TotalSize, drive.AvailableFreeSpace);
    }

    public static async Task<(bool Success, long Milliseconds)> TestNetworkAsync(string host = "1.1.1.1")
    {
        using var ping = new Ping();
        var sw = Stopwatch.StartNew();
        try
        {
            var reply = await ping.SendPingAsync(host, 2500);
            sw.Stop();
            return (reply.Status == IPStatus.Success, sw.ElapsedMilliseconds);
        }
        catch { sw.Stop(); return (false, sw.ElapsedMilliseconds); }
    }
}
