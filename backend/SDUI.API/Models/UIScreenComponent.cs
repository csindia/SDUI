using System.ComponentModel.DataAnnotations;

namespace SDUI.API.Models;

public class UIScreenComponent
{
    public int Id { get; set; }
    
    public int ScreenId { get; set; }
    
    public int ComponentTypeId { get; set; }
    
    [Required]
    public string ComponentConfig { get; set; } = "{}";
    
    public int DisplayOrder { get; set; } = 0;
    
    public bool IsVisible { get; set; } = true;
    
    [MaxLength(500)]
    public string? VisibilityCondition { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public UIScreen Screen { get; set; } = null!;
    public UIComponentType ComponentType { get; set; } = null!;
}
