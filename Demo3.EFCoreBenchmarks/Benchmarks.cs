using BenchmarkDotNet.Attributes;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Testcontainers.MsSql;

[MemoryDiagnoser(displayGenColumns: false)]
[HideColumns("Job", "Error", "StdDev", "Median", "RatioSD")]
public class Benchmarks
{
    private MsSqlContainer _container = default!;
    private DbContextOptions<BlogsContext> _options = default!;

    private const int BlogCount = 10_000;
    private const int ViewerThreshold = 3;
    private const string DatabaseName = "EfJsonComplexBenchmarks";

    [GlobalSetup]
    public async Task GlobalSetup()
    {
        // Start SQL Server-container
        _container = new MsSqlBuilder()
            .WithPassword("yourStrong(!)Password")
            .Build();

        await _container.StartAsync();

        // Connection string fra container peker typisk på master; vi setter vår egen database
        var baseConnectionString = _container.GetConnectionString();
        var csBuilder = new SqlConnectionStringBuilder(baseConnectionString)
        {
            InitialCatalog = DatabaseName
        };
        var connectionString = csBuilder.ConnectionString;

        var optionsBuilder = new DbContextOptionsBuilder<BlogsContext>()
            .UseSqlServer(connectionString);

        _options = optionsBuilder.Options;

        // Opprett database og schema
        await using var db = new BlogsContext(_options);
        await db.Database.EnsureCreatedAsync();

        await SeedDataAsync(db);
    }

    [GlobalCleanup]
    public async Task GlobalCleanup()
    {
        await _container.StopAsync();
        await _container.DisposeAsync();
    }

    private static async Task SeedDataAsync(BlogsContext db)
    {
        db.ChangeTracker.AutoDetectChangesEnabled = false;

        var jsonBlogs = new List<JsonBlog>(capacity: BlogCount);
        var relBlogs = new List<RelationalBlog>(capacity: BlogCount);
        var relDetails = new List<RelationalBlogDetails>(capacity: BlogCount);

        for (int i = 1; i <= BlogCount; i++)
        {
            // Litt variert viewers-count: 0–9
            int viewers = i % 10;

            var tags = new[]
            {
                $"efcore-{i}",
                $"dotnet-{i % 50}",
                $"tag-{i % 10}"
            };

            // JSON-variant
            var jsonBlog = new JsonBlog
            {
                Tags = tags,
                Details = new BlogDetails
                {
                    Description = $"JSON blog {i}",
                    Viewers = viewers
                }
            };
            jsonBlogs.Add(jsonBlog);

            // Relasjonell variant
            var relBlog = new RelationalBlog
            {
                Tags = tags
            };
            relBlogs.Add(relBlog);

            relDetails.Add(new RelationalBlogDetails
            {
                Blog = relBlog,
                Description = $"Relational blog {i}",
                Viewers = viewers
            });
        }

        db.JsonBlogs.AddRange(jsonBlogs);
        db.RelationalBlogs.AddRange(relBlogs);
        db.RelationalBlogDetails.AddRange(relDetails);

        await db.SaveChangesAsync();
    }

    // === BENCHMARKS ===

    [Benchmark(Baseline = true)]
    public async Task<List<JsonBlog>> Json_Filter_ByViewers()
    {
        await using var db = new BlogsContext(_options);

        // Direkte mot JSON-kompleks type
        return await db.JsonBlogs
            .Where(b => b.Details.Viewers > ViewerThreshold)
            .ToListAsync();
    }

    [Benchmark]
    public async Task<List<RelationalBlog>> Relational_Filter_ByViewers_Navigation()
    {
        await using var db = new BlogsContext(_options);

        // Klassisk én-til-én med navigasjon
        return await db.RelationalBlogs
            .Include(b => b.Details)
            .Where(b => b.Details.Viewers > ViewerThreshold)
            .ToListAsync();
    }

    [Benchmark]
    public async Task<List<RelationalBlog>> Relational_Filter_ByViewers_ExplicitJoin()
    {
        await using var db = new BlogsContext(_options);

        var query =
            from b in db.RelationalBlogs
            join d in db.RelationalBlogDetails on b.Id equals d.BlogId
            where d.Viewers > ViewerThreshold
            select b;

        return await query.ToListAsync();
    }
}