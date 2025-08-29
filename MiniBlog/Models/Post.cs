namespace MiniBlog.Models;

public record Post(Guid Id, string Title, string Content, DateTime CreatedUtc);
public class CreatePostRequest
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}
