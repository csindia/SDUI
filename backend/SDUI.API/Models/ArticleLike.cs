namespace SDUI.API.Models;

public class ArticleLike
{
    public int Id { get; set; }
    
    public int UserId { get; set; }
    
    public int ArticleId { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public User User { get; set; } = null!;
    public Article Article { get; set; } = null!;
}
