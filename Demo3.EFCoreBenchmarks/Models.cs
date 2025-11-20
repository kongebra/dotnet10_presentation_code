public class JsonBlog
{
    public int Id { get; set; }

    public string[] Tags { get; set; } = Array.Empty<string>();

    public required BlogDetails Details { get; set; }
}

public class BlogDetails
{
    public string? Description { get; set; }
    public int Viewers { get; set; }
}

public class RelationalBlog
{
    public int Id { get; set; }

    public string[] Tags { get; set; } = Array.Empty<string>();

    public RelationalBlogDetails Details { get; set; } = default!;
}

public class RelationalBlogDetails
{
    public int Id { get; set; }

    public string? Description { get; set; }
    public int Viewers { get; set; }

    public int BlogId { get; set; }
    public RelationalBlog Blog { get; set; } = default!;
}