namespace DashboardConstructor.Models;

public class DataSource
{
    public int Id { get; set; }

    public int DashboardId { get; set; }

    public Dashboard? Dashboard { get; set; }

    public string Name { get; set; } = string.Empty;

    public string SourceType { get; set; } = "Manual";

    public string? FileName { get; set; }

    public string? DataJson { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
