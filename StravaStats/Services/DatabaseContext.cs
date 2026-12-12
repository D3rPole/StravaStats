using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using StravaStats.Model;

namespace StravaStats.Services;

public class DatabaseContext : DbContext
{
    private readonly string sqliteFilePath;
    private static readonly PostLoadInterceptor PostLoad = new();
    public DatabaseContext(DbContextOptions<DatabaseContext> options, ILogger<DatabaseContext> logger, IConfiguration configuration) : base(options)
    {
        sqliteFilePath = configuration["DatabaseFile"];
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite($"Data Source={sqliteFilePath}");
        optionsBuilder.AddInterceptors(PostLoad);
        optionsBuilder.EnableSensitiveDataLogging();
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);
        configurationBuilder.Properties<EdgeKey>().HaveConversion<EdgeKeyConverter>();
        configurationBuilder.Properties<Coordinate>().HaveConversion<CoordinateConverter>();
        configurationBuilder.Properties<List<TrackingPoint>>()
            .HaveConversion<TrackingPointListConverter, TrackingPointListComparer>();
    }
    public DbSet<StravaStats.Model.Activity> Activities { get; set; }
}

public interface IPostLoad { void OnLoaded(); }
public interface IBeforeSave { void OnSaving(); }

public class PostLoadInterceptor : IMaterializationInterceptor
{
    public object InitializedInstance(MaterializationInterceptionData data, object entity)
    {
        if (entity is IPostLoad p) p.OnLoaded();
        return entity;
    }
}

public class SaveChangesInterceptor : ISaveChangesInterceptor
{
    public object InitializedInstance(MaterializationInterceptionData data, object entity)
    {
        if (entity is IBeforeSave s) s.OnSaving();
        return entity;
    }
}