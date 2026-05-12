using DashboardConstructor.Models;
using Microsoft.EntityFrameworkCore;

namespace DashboardConstructor.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Dashboard> Dashboards => Set<Dashboard>();

    public DbSet<Widget> Widgets => Set<Widget>();

    public DbSet<DataSource> DataSources => Set<DataSource>();
}
