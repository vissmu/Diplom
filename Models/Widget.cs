namespace DashboardConstructor.Models;

public class Widget
{
    public int Id { get; set; }

    public int DashboardId { get; set; }

    public Dashboard? Dashboard { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Type { get; set; } = "Card";

    public int X { get; set; }

    public int Y { get; set; }

    public int Width { get; set; } = 3;

    public int Height { get; set; } = 2;

    public string? SettingsJson { get; set; }

    public string? DataJson { get; set; }
}