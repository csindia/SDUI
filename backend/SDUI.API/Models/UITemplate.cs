using System.ComponentModel.DataAnnotations;

namespace SDUI.API.Models;

public class UITemplate
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [MaxLength(500)]
    public string? Description { get; set; }
    
    public int ComponentTypeId { get; set; }
    
    [Required]
    public string TemplateConfig { get; set; } = "{}";
    
    public bool IsDefault { get; set; } = false;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public UIComponentType ComponentType { get; set; } = null!;
}
