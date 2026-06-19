var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var blogs = new List<Blog>
{
    new Blog
    {
        Title = "My First Blog",
        Body = "This is the content of my first blog."
    },
    new Blog
    {
        Title = "My Second Blog",
        Body = "This is the content of my second blog."
    }
};

app.MapGet("/", () => "I am a blog.");

app.MapGet("/blogs", () =>
{
    return Results.Ok(blogs);
});

app.MapGet("/blogs/{id}", (int id) =>
{
    if (id < 0 || id >= blogs.Count)
    {
        return Results.NotFound("Blog not found");
    }

    return Results.Ok(blogs[id]);
});

app.MapPost("/blogs", (Blog blog) =>
{
    blogs.Add(blog);
    return Results.Created($"/blogs/{blogs.Count - 1}", blog);
});

app.Run();

public class Blog
{
    public string Title { get; set; } = "";
    public string Body { get; set; } = "";
}