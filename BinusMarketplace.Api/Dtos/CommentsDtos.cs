namespace BinusMarketplace.Api.Dtos;

public class CommentDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = "";
    public string? UserPhotoUrl { get; set; }
    public string Text { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

public class CreateCommentDto
{
    public string? Text { get; set; }
}
