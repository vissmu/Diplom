using System.Text.Json;
using DashboardConstructor.Data;
using DashboardConstructor.Models;
using Microsoft.EntityFrameworkCore;

namespace DashboardConstructor.Services;

public class DashboardService
{
    private readonly AppDbContext _context;

    public DashboardService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Dashboard>> GetDashboardsAsync()
    {
        return await _context.Dashboards
            .Include(d => d.Widgets)
            .OrderByDescending(d => d.UpdatedAt)
            .ToListAsync();
    }

    public async Task<Dashboard?> GetDashboardByIdAsync(int id)
    {
        return await _context.Dashboards
            .Include(d => d.Widgets.OrderBy(w => w.Y).ThenBy(w => w.X))
            .Include(d => d.DataSources.OrderByDescending(s => s.CreatedAt))
            .FirstOrDefaultAsync(d => d.Id == id);
    }

    public async Task<Dashboard> CreateDashboardAsync(string name)
    {
        var dashboard = new Dashboard
        {
            Name = string.IsNullOrWhiteSpace(name) ? "Новый дашборд" : name.Trim(),
            Description = "Персональный дашборд пользователя",
            UserName = "default",
            Theme = "light",
            AccentColor = "#2563eb",
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };

        _context.Dashboards.Add(dashboard);
        await _context.SaveChangesAsync();

        return dashboard;
    }

    public async Task UpdateDashboardAsync(int dashboardId, string name, string? description)
    {
        var dashboard = await _context.Dashboards.FindAsync(dashboardId);

        if (dashboard is null)
            return;

        dashboard.Name = string.IsNullOrWhiteSpace(name) ? "Дашборд" : name.Trim();
        dashboard.Description = description?.Trim();
        dashboard.UpdatedAt = DateTime.Now;

        await _context.SaveChangesAsync();
    }

    public async Task UpdateDashboardSettingsAsync(int dashboardId, string theme, string accentColor)
    {
        var dashboard = await _context.Dashboards.FindAsync(dashboardId);

        if (dashboard is null)
            return;

        var allowedThemes = new[] { "light", "soft", "dark" };

        dashboard.Theme = allowedThemes.Contains(theme) ? theme : "light";
        dashboard.AccentColor = string.IsNullOrWhiteSpace(accentColor) ? "#2563eb" : accentColor;
        dashboard.SettingsJson = JsonSerializer.Serialize(new DashboardSettingsData
        {
            Theme = dashboard.Theme,
            AccentColor = dashboard.AccentColor
        });
        dashboard.UpdatedAt = DateTime.Now;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteDashboardAsync(int dashboardId)
    {
        var dashboard = await _context.Dashboards
            .Include(d => d.Widgets)
            .Include(d => d.DataSources)
            .FirstOrDefaultAsync(d => d.Id == dashboardId);

        if (dashboard is null)
            return;

        _context.Dashboards.Remove(dashboard);
        await _context.SaveChangesAsync();
    }

    public async Task<Widget> AddCardWidgetAsync(int dashboardId)
    {
        var widget = new Widget
        {
            DashboardId = dashboardId,
            Title = "Новая карточка",
            Type = "Card",
            X = 0,
            Y = 0,
            Width = 3,
            Height = 2,
            DataJson = JsonSerializer.Serialize(new CardWidgetData
            {
                Text = "Текст карточки"
            })
        };

        await AddWidgetAndUpdateDashboardAsync(widget);
        await SynchronizeDataSourcesAsync(dashboardId);

        return widget;
    }

    public async Task<Widget> AddTableWidgetAsync(int dashboardId)
    {
        var data = new TableWidgetData
        {
            Headers = new List<string> { "Показатель", "Значение" },
            Rows = new List<List<string>>
            {
                new() { "Доход", "120000" },
                new() { "Расход", "45000" },
                new() { "Прибыль", "75000" }
            }
        };

        var widget = new Widget
        {
            DashboardId = dashboardId,
            Title = "Новая таблица",
            Type = "Table",
            X = 0,
            Y = 0,
            Width = 5,
            Height = 3,
            DataJson = JsonSerializer.Serialize(data)
        };

        await AddWidgetAndUpdateDashboardAsync(widget);
        await SynchronizeDataSourcesAsync(dashboardId);

        return widget;
    }

    public async Task<Widget> AddChartWidgetAsync(int dashboardId)
    {
        var data = new ChartWidgetData
        {
            ChartType = "bar",
            Labels = new List<string> { "Январь", "Февраль", "Март", "Апрель" },
            Values = new List<decimal> { 25, 40, 32, 55 }
        };

        var widget = new Widget
        {
            DashboardId = dashboardId,
            Title = "Новый график",
            Type = "Chart",
            X = 0,
            Y = 0,
            Width = 5,
            Height = 4,
            DataJson = JsonSerializer.Serialize(data)
        };

        await AddWidgetAndUpdateDashboardAsync(widget);
        await SynchronizeDataSourcesAsync(dashboardId);

        return widget;
    }

    public async Task<Widget> AddDiagramWidgetAsync(int dashboardId)
    {
        var data = new ChartWidgetData
        {
            ChartType = "pie",
            Labels = new List<string> { "Задачи", "Финансы", "Проекты", "Учёба" },
            Values = new List<decimal> { 35, 25, 20, 20 }
        };

        var widget = new Widget
        {
            DashboardId = dashboardId,
            Title = "Новая диаграмма",
            Type = "Diagram",
            X = 0,
            Y = 0,
            Width = 4,
            Height = 4,
            DataJson = JsonSerializer.Serialize(data)
        };

        await AddWidgetAndUpdateDashboardAsync(widget);
        await SynchronizeDataSourcesAsync(dashboardId);

        return widget;
    }

    public async Task<Widget> AddImportedTableWidgetAsync(
        int dashboardId,
        string fileName,
        List<string> headers,
        List<List<string>> rows)
    {
        var data = new TableWidgetData
        {
            Headers = headers,
            Rows = rows
        };

        var widget = new Widget
        {
            DashboardId = dashboardId,
            Title = $"Таблица из файла {fileName}",
            Type = "Table",
            X = 0,
            Y = 0,
            Width = 6,
            Height = 4,
            DataJson = JsonSerializer.Serialize(data)
        };

        await AddWidgetAndUpdateDashboardAsync(widget);
        await SynchronizeDataSourcesAsync(dashboardId);

        return widget;
    }

    public async Task<Widget> AddImportedChartWidgetAsync(
        int dashboardId,
        string fileName,
        string chartType,
        List<string> labels,
        List<decimal> values)
    {
        var data = new ChartWidgetData
        {
            ChartType = string.IsNullOrWhiteSpace(chartType) ? "bar" : chartType,
            Labels = labels,
            Values = values
        };

        var widget = new Widget
        {
            DashboardId = dashboardId,
            Title = $"График из файла {fileName}",
            Type = chartType is "pie" or "doughnut" ? "Diagram" : "Chart",
            X = 0,
            Y = 0,
            Width = 6,
            Height = 4,
            DataJson = JsonSerializer.Serialize(data)
        };

        await AddWidgetAndUpdateDashboardAsync(widget);
        await SynchronizeDataSourcesAsync(dashboardId);

        return widget;
    }

    public async Task UpdateCardWidgetAsync(int widgetId, string title, string text)
    {
        var widget = await _context.Widgets
            .Include(w => w.Dashboard)
            .FirstOrDefaultAsync(w => w.Id == widgetId);

        if (widget is null)
            return;

        widget.Title = string.IsNullOrWhiteSpace(title) ? "Карточка" : title.Trim();
        widget.Type = "Card";
        widget.DataJson = JsonSerializer.Serialize(new CardWidgetData
        {
            Text = text?.Trim() ?? string.Empty
        });

        TouchDashboard(widget.Dashboard);
        await _context.SaveChangesAsync();
        await SynchronizeDataSourcesAsync(widget.DashboardId);
    }

    public async Task UpdateTableWidgetAsync(
        int widgetId,
        string title,
        List<string> headers,
        List<List<string>> rows)
    {
        var widget = await _context.Widgets
            .Include(w => w.Dashboard)
            .FirstOrDefaultAsync(w => w.Id == widgetId);

        if (widget is null)
            return;

        widget.Title = string.IsNullOrWhiteSpace(title) ? "Таблица" : title.Trim();
        widget.Type = "Table";
        widget.DataJson = JsonSerializer.Serialize(new TableWidgetData
        {
            Headers = headers,
            Rows = rows
        });

        TouchDashboard(widget.Dashboard);
        await _context.SaveChangesAsync();
        await SynchronizeDataSourcesAsync(widget.DashboardId);
    }

    public async Task UpdateChartWidgetAsync(
        int widgetId,
        string title,
        string chartType,
        List<string> labels,
        List<decimal> values)
    {
        var widget = await _context.Widgets
            .Include(w => w.Dashboard)
            .FirstOrDefaultAsync(w => w.Id == widgetId);

        if (widget is null)
            return;

        var normalizedChartType = string.IsNullOrWhiteSpace(chartType) ? "bar" : chartType;

        widget.Title = string.IsNullOrWhiteSpace(title) ? "График" : title.Trim();
        widget.Type = normalizedChartType is "pie" or "doughnut" ? "Diagram" : "Chart";
        widget.DataJson = JsonSerializer.Serialize(new ChartWidgetData
        {
            ChartType = normalizedChartType,
            Labels = labels,
            Values = values
        });

        TouchDashboard(widget.Dashboard);
        await _context.SaveChangesAsync();
        await SynchronizeDataSourcesAsync(widget.DashboardId);
    }

    public async Task UpdateWidgetLayoutsAsync(List<WidgetLayoutUpdate> layouts)
    {
        if (layouts.Count == 0)
            return;

        var ids = layouts.Select(l => l.WidgetId).ToList();

        var widgets = await _context.Widgets
            .Include(w => w.Dashboard)
            .Where(w => ids.Contains(w.Id))
            .ToListAsync();

        foreach (var widget in widgets)
        {
            var layout = layouts.FirstOrDefault(l => l.WidgetId == widget.Id);

            if (layout is null)
                continue;

            widget.X = Math.Max(0, layout.X);
            widget.Y = Math.Max(0, layout.Y);
            widget.Width = Math.Max(1, layout.Width);
            widget.Height = Math.Max(1, layout.Height);

            TouchDashboard(widget.Dashboard);
        }

        await _context.SaveChangesAsync();
    }



    public async Task<Widget?> DuplicateWidgetAsync(int widgetId)
    {
        var original = await _context.Widgets
            .Include(w => w.Dashboard)
            .FirstOrDefaultAsync(w => w.Id == widgetId);

        if (original is null)
            return null;

        var copy = new Widget
        {
            DashboardId = original.DashboardId,
            Title = $"Копия — {original.Title}",
            Type = original.Type,
            X = original.X + 1,
            Y = original.Y + 1,
            Width = original.Width,
            Height = original.Height,
            SettingsJson = original.SettingsJson,
            DataJson = original.DataJson
        };

        _context.Widgets.Add(copy);
        TouchDashboard(original.Dashboard);
        await _context.SaveChangesAsync();
        await SynchronizeDataSourcesAsync(original.DashboardId);

        return copy;
    }

    public async Task ResetWidgetLayoutAsync(int dashboardId)
    {
        var dashboard = await _context.Dashboards
            .Include(d => d.Widgets)
            .FirstOrDefaultAsync(d => d.Id == dashboardId);

        if (dashboard is null)
            return;

        var x = 0;
        var y = 0;
        const int columns = 12;

        foreach (var widget in dashboard.Widgets.OrderBy(w => w.Id))
        {
            var width = widget.Type switch
            {
                "Card" => 4,
                "Table" => 6,
                "Chart" => 6,
                "Diagram" => 4,
                _ => 4
            };

            var height = widget.Type switch
            {
                "Card" => 3,
                "Table" => 4,
                "Chart" => 4,
                "Diagram" => 4,
                _ => 3
            };

            if (x + width > columns)
            {
                x = 0;
                y += 4;
            }

            widget.X = x;
            widget.Y = y;
            widget.Width = width;
            widget.Height = height;

            x += width;
        }

        TouchDashboard(dashboard);
        await _context.SaveChangesAsync();
    }

    public async Task ClearDashboardWidgetsAsync(int dashboardId)
    {
        var dashboard = await _context.Dashboards
            .Include(d => d.Widgets)
            .Include(d => d.DataSources)
            .FirstOrDefaultAsync(d => d.Id == dashboardId);

        if (dashboard is null)
            return;

        if (dashboard.Widgets.Count > 0)
            _context.Widgets.RemoveRange(dashboard.Widgets);

        if (dashboard.DataSources.Count > 0)
            _context.DataSources.RemoveRange(dashboard.DataSources);

        TouchDashboard(dashboard);
        await _context.SaveChangesAsync();
    }

    public async Task SynchronizeDataSourcesAsync(int dashboardId)
    {
        var dashboard = await _context.Dashboards
            .Include(d => d.Widgets.OrderBy(w => w.Y).ThenBy(w => w.X))
            .Include(d => d.DataSources)
            .FirstOrDefaultAsync(d => d.Id == dashboardId);

        if (dashboard is null)
            return;

        if (dashboard.DataSources.Count > 0)
        {
            _context.DataSources.RemoveRange(dashboard.DataSources);
        }

        foreach (var widget in dashboard.Widgets)
        {
            var isImported = widget.Title.Contains("из файла", StringComparison.OrdinalIgnoreCase)
                || widget.Title.Contains("CSV", StringComparison.OrdinalIgnoreCase);

            _context.DataSources.Add(new DataSource
            {
                DashboardId = dashboardId,
                Name = GetDataSourceName(widget, isImported),
                FileName = isImported ? "CSV-файл" : null,
                SourceType = isImported ? "Csv" : "Manual",
                DataJson = widget.DataJson,
                CreatedAt = DateTime.Now
            });
        }

        await _context.SaveChangesAsync();
    }

    public async Task DeleteWidgetAsync(int widgetId)
    {
        var widget = await _context.Widgets
            .Include(w => w.Dashboard)
            .FirstOrDefaultAsync(w => w.Id == widgetId);

        if (widget is null)
            return;

        var dashboardId = widget.DashboardId;

        TouchDashboard(widget.Dashboard);
        _context.Widgets.Remove(widget);
        await _context.SaveChangesAsync();

        await SynchronizeDataSourcesAsync(dashboardId);
    }

    private async Task AddWidgetAndUpdateDashboardAsync(Widget widget)
    {
        _context.Widgets.Add(widget);

        var dashboard = await _context.Dashboards.FindAsync(widget.DashboardId);
        TouchDashboard(dashboard);

        await _context.SaveChangesAsync();
    }

    private static string GetDataSourceName(Widget widget, bool isImported)
    {
        if (isImported)
            return $"CSV-данные виджета «{widget.Title}»";

        return widget.Type switch
        {
            "Card" => $"Ручные данные карточки «{widget.Title}»",
            "Table" => $"Ручные данные таблицы «{widget.Title}»",
            "Chart" => $"Ручные данные графика «{widget.Title}»",
            "Diagram" => $"Ручные данные диаграммы «{widget.Title}»",
            _ => $"Ручные данные виджета «{widget.Title}»"
        };
    }

    private static void TouchDashboard(Dashboard? dashboard)
    {
        if (dashboard is not null)
        {
            dashboard.UpdatedAt = DateTime.Now;
        }
    }

    private class DashboardSettingsData
    {
        public string Theme { get; set; } = "light";

        public string AccentColor { get; set; } = "#2563eb";
    }

    private class CardWidgetData
    {
        public string Text { get; set; } = string.Empty;
    }

    private class TableWidgetData
    {
        public List<string> Headers { get; set; } = new();

        public List<List<string>> Rows { get; set; } = new();
    }

    private class ChartWidgetData
    {
        public string ChartType { get; set; } = "bar";

        public List<string> Labels { get; set; } = new();

        public List<decimal> Values { get; set; } = new();
    }
}
