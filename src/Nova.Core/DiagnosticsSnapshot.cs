namespace Nova.Core;

public sealed record DiagnosticsSnapshot(
    double CpuPercent,
    double MemoryPercent,
    double UsedMemoryGb,
    double TotalMemoryGb,
    string WindowsName,
    string WindowsVersion,
    DateTime SampledAt);
