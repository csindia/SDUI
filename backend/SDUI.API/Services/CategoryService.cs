using Microsoft.EntityFrameworkCore;
using SDUI.API.Data;
using SDUI.API.DTOs;
using SDUI.API.Models;

namespace SDUI.API.Services;

public interface ICategoryService
{
    Task<List<CategoryDto>> GetAllCategoriesAsync();
    Task<CategoryDto?> GetCategoryBySlugAsync(string slug);
    Task<Category> CreateCategoryAsync(CreateCategoryDto dto);
}

public class CategoryService : ICategoryService
{
    private readonly SDUIDbContext _context;

    public CategoryService(SDUIDbContext context)
    {
        _context = context;
    }

    public async Task<List<CategoryDto>> GetAllCategoriesAsync()
    {
        return await _context.Categories
            .Where(c => c.IsActive)
            .OrderBy(c => c.DisplayOrder)
            .Select(c => new CategoryDto(
                c.Id,
                c.Name,
                c.Slug,
                c.Description,
                c.IconName,
                c.Color
            ))
            .ToListAsync();
    }

    public async Task<CategoryDto?> GetCategoryBySlugAsync(string slug)
    {
        var category = await _context.Categories
            .FirstOrDefaultAsync(c => c.Slug == slug && c.IsActive);

        if (category == null) return null;

        return new CategoryDto(
            category.Id,
            category.Name,
            category.Slug,
            category.Description,
            category.IconName,
            category.Color
        );
    }

    public async Task<Category> CreateCategoryAsync(CreateCategoryDto dto)
    {
        var category = new Category
        {
            Name = dto.Name,
            Slug = GenerateSlug(dto.Name),
            Description = dto.Description,
            IconName = dto.IconName,
            Color = dto.Color,
            ParentCategoryId = dto.ParentCategoryId
        };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
        return category;
    }

    private static string GenerateSlug(string name)
    {
        return name.ToLower().Replace(" ", "-").Replace("&", "and");
    }
}
