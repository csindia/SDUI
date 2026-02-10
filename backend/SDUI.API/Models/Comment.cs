using System.ComponentModel.DataAnnotations;

namespace SDUI.API.Models;

public class Comment
{
    public int Id { get; set; }
    
    public int ArticleId { get; set; }
    
    public int UserId { get; set; }
    
    public int? ParentCommentId { get; set; }
    
    [Required]
    [MaxLength(2000)]
    public string Content { get; set; } = string.Empty;
    
    public int LikeCount { get; set; } = 0;
    
    public bool IsApproved { get; set; } = true;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public Article Article { get; set; } = null!;
    public User User { get; set; } = null!;
    public Comment? ParentComment { get; set; }
    public ICollection<Comment> Replies { get; set; } = new List<Comment>();
}
