using System.ComponentModel.DataAnnotations;

namespace SDUI.API.Models;

public class Article
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(500)]
    public string Title { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(500)]
    public string Slug { get; set; } = string.Empty;
    
    [MaxLength(1000)]
    public string? Summary { get; set; }
    
    [Required]
    public string Content { get; set; } = string.Empty;
    
    [MaxLength(500)]
    public string? FeaturedImageUrl { get; set; }
    
    [MaxLength(500)]
    public string? ThumbnailUrl { get; set; }
    
    public int AuthorId { get; set; }
    
    public int CategoryId { get; set; }
    
    [MaxLength(500)]
    public string? Tags { get; set; }
    
    [MaxLength(50)]
    public string Status { get; set; } = "Draft";
    
    public bool IsFeatured { get; set; } = false;
    
    public bool IsBreakingNews { get; set; } = false;
    
    public int ViewCount { get; set; } = 0;
    
    public int LikeCount { get; set; } = 0;
    
    public int CommentCount { get; set; } = 0;
    
    public int ReadTimeMinutes { get; set; } = 5;
    
    public DateTime? PublishedAt { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public User Author { get; set; } = null!;
    public Category Category { get; set; } = null!;
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<Bookmark> Bookmarks { get; set; } = new List<Bookmark>();
    public ICollection<ArticleLike> Likes { get; set; } = new List<ArticleLike>();
}
