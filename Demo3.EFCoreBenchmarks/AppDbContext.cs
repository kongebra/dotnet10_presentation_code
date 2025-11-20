using Microsoft.EntityFrameworkCore;

public class BlogsContext : DbContext
{
    public DbSet<JsonBlog> JsonBlogs => Set<JsonBlog>();
    public DbSet<RelationalBlog> RelationalBlogs => Set<RelationalBlog>();
    public DbSet<RelationalBlogDetails> RelationalBlogDetails => Set<RelationalBlogDetails>();

    public BlogsContext(DbContextOptions<BlogsContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // JSON-variant: BlogDetails lagres som JSON-kolonne
        modelBuilder.Entity<JsonBlog>(b =>
        {
            b.ToTable("Blogs_Json");

            b.HasKey(x => x.Id);

            b.Property(x => x.Tags)
                .IsRequired();

            b.ComplexProperty(x => x.Details, nav =>
            {
                // Viktig: mappe kompleks type til JSON
                nav.ToJson();
                nav.Property(d => d.Description);
                nav.Property(d => d.Viewers);
            });
        });

        // Relasjonell variant: egen tabell for detaljer
        modelBuilder.Entity<RelationalBlog>(b =>
        {
            b.ToTable("Blogs_Relational");

            b.HasKey(x => x.Id);

            b.Property(x => x.Tags)
                .IsRequired();

            b.HasOne(x => x.Details)
                .WithOne(d => d.Blog)
                .HasForeignKey<RelationalBlogDetails>(d => d.BlogId)
                .IsRequired();
        });

        modelBuilder.Entity<RelationalBlogDetails>(b =>
        {
            b.ToTable("Blogs_Relational_Details");

            b.HasKey(x => x.Id);

            b.Property(x => x.Viewers);
            b.Property(x => x.Description);

            b.HasIndex(x => x.Viewers);
        });

        base.OnModelCreating(modelBuilder);
    }
}