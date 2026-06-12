using System;

namespace GUiWinevdm.Models;

public class AppEntry
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string ExePath { get; set; } = string.Empty;
    public string IconPath { get; set; } = string.Empty;
    public string Arguments { get; set; } = string.Empty;
    public DateTime AddedDate { get; set; } = DateTime.Now;
    public DateTime? LastRun { get; set; }
}
