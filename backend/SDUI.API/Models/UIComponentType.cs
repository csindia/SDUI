using System.ComponentModel.DataAnnotations;

namespace SDUI.API.Models;

public class UIComponentType
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [MaxLength(500)]
    public string? Description { get; set; }
    
    public string? SchemaDefinition { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public ICollection<UIScreenComponent> ScreenComponents { get; set; } = new List<UIScreenComponent>();
    public ICollection<UITemplate> Templates { get; set; } = new List<UITemplate>();
}
