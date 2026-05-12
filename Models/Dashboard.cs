namespace DashboardConstructor.Models;

public class Dashboard
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string UserName { get; set; } = "default";

    public string Theme { get; set; } = "light";

    public string AccentColor { get; set; } = "#2563eb";

    public string? SettingsJson { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    public List<Widget> Widgets { get; set; } = new();

    public List<DataSource> DataSources { get; set; } = new();
}
