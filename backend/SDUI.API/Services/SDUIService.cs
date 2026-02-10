using Microsoft.EntityFrameworkCore;
using SDUI.API.Data;
using SDUI.API.DTOs;
using System.Text.Json;

namespace SDUI.API.Services;

public interface ISDUIService
{
    Task<UIScreenDto?> GetScreenAsync(string route);
    Task<List<UIComponentTypeDto>> GetComponentTypesAsync();
    Task<List<UITemplateDto>> GetTemplatesAsync();
}

public class SDUIService : ISDUIService
{
    private readonly SDUIDbContext _context;
    private readonly IArticleService _articleService;
    private readonly ICategoryService _categoryService;

    public SDUIService(
        SDUIDbContext context,
        IArticleService articleService,
        ICategoryService categoryService)
    {
        _context = context;
        _articleService = articleService;
        _categoryService = categoryService;
    }

    public async Task<UIScreenDto?> GetScreenAsync(string route)
    {
        var screen = await _context.UIScreens
            .Include(s => s.Components.Where(c => c.IsVisible))
                .ThenInclude(c => c.ComponentType)
            .FirstOrDefaultAsync(s => s.Route == route && s.IsActive);

        if (screen == null) return null;

        var components = new List<UIComponentDto>();

        foreach (var component in screen.Components.OrderBy(c => c.DisplayOrder))
        {
            var config = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(component.ComponentConfig);
            var data = await ResolveDataAsync(component.ComponentType.Name, config);

            components.Add(new UIComponentDto(
                component.ComponentType.Name,
                component.DisplayOrder,
                config ?? new Dictionary<string, JsonElement>(),
                data
            ));
        }

        return new UIScreenDto(
            screen.Name,
            screen.Route,
            screen.Title,
            components
        );
    }

    public async Task<List<UIComponentTypeDto>> GetComponentTypesAsync()
    {
        return await _context.UIComponentTypes
            .Where(c => c.IsActive)
            .Select(c => new UIComponentTypeDto(
                c.Id,
                c.Name,
                c.Description,
                c.SchemaDefinition
            ))
            .ToListAsync();
    }

    public async Task<List<UITemplateDto>> GetTemplatesAsync()
    {
        var templates = await _context.UITemplates
            .Include(t => t.ComponentType)
            .ToListAsync();

        return templates.Select(t => new UITemplateDto(
            t.Id,
            t.Name,
            t.Description,
            t.ComponentType.Name,
            JsonSerializer.Deserialize<object>(t.TemplateConfig)!,
            t.IsDefault
        )).ToList();
    }

    private async Task<object?> ResolveDataAsync(string componentType, Dictionary<string, JsonElement>? config)
    {
        if (config == null) return null;

        return componentType switch
        {
            "HeroArticle" => await ResolveHeroArticleDataAsync(config),
            "ArticleList" => await ResolveArticleListDataAsync(config),
            "CategoryTabs" => await ResolveCategoryTabsDataAsync(config),
            "Carousel" => await ResolveCarouselDataAsync(config),
            "BreakingNews" => await ResolveBreakingNewsDataAsync(config),
            "RelatedArticles" => await ResolveRelatedArticlesDataAsync(config),
            _ => null
        };
    }

    private async Task<object?> ResolveHeroArticleDataAsync(Dictionary<string, JsonElement> config)
    {
        if (config.TryGetValue("dataSource", out var dataSource))
        {
            var source = dataSource.GetString();
            if (source == "featuredArticle")
            {
                return await _articleService.GetFeaturedArticleAsync();
            }
        }

        if (config.TryGetValue("articleId", out var articleIdElement))
        {
            var articleId = articleIdElement.GetInt32();
            // Could fetch specific article by ID if needed
        }

        return await _articleService.GetFeaturedArticleAsync();
    }

    private async Task<object?> ResolveArticleListDataAsync(Dictionary<string, JsonElement> config)
    {
        var limit = config.TryGetValue("limit", out var limitElement) ? limitElement.GetInt32() : 10;

        if (config.TryGetValue("dataSource", out var dataSource))
        {
            var source = dataSource.GetString();
            
            return source switch
            {
                "latestArticles" => await _articleService.GetLatestArticlesAsync(limit),
                "trendingArticles" => await _articleService.GetTrendingArticlesAsync(limit),
                "featuredArticles" => await _articleService.GetFeaturedArticlesAsync(limit),
                "categoryArticles" when config.TryGetValue("categorySlug", out var slugElement) => 
                    await _articleService.GetArticlesByCategoryAsync(slugElement.GetString()!, limit),
                _ => await _articleService.GetLatestArticlesAsync(limit)
            };
        }

        return await _articleService.GetLatestArticlesAsync(limit);
    }

    private async Task<object?> ResolveCategoryTabsDataAsync(Dictionary<string, JsonElement> config)
    {
        if (config.TryGetValue("dataSource", out var dataSource))
        {
            var source = dataSource.GetString();
            if (source == "allCategories")
            {
                return await _categoryService.GetAllCategoriesAsync();
            }
        }

        return await _categoryService.GetAllCategoriesAsync();
    }

    private async Task<object?> ResolveCarouselDataAsync(Dictionary<string, JsonElement> config)
    {
        var limit = config.TryGetValue("limit", out var limitElement) ? limitElement.GetInt32() : 5;

        if (config.TryGetValue("dataSource", out var dataSource))
        {
            var source = dataSource.GetString();
            
            return source switch
            {
                "trendingArticles" => await _articleService.GetTrendingArticlesAsync(limit),
                "featuredArticles" => await _articleService.GetFeaturedArticlesAsync(limit),
                _ => await _articleService.GetTrendingArticlesAsync(limit)
            };
        }

        return await _articleService.GetTrendingArticlesAsync(limit);
    }

    private async Task<object?> ResolveBreakingNewsDataAsync(Dictionary<string, JsonElement> config)
    {
        var limit = config.TryGetValue("limit", out var limitElement) ? limitElement.GetInt32() : 5;

        if (config.TryGetValue("dataSource", out var dataSource))
        {
            var source = dataSource.GetString();
            if (source == "breaking")
            {
                return await _articleService.GetBreakingNewsAsync(limit);
            }
        }

        return await _articleService.GetBreakingNewsAsync(limit);
    }

    private async Task<object?> ResolveRelatedArticlesDataAsync(Dictionary<string, JsonElement> config)
    {
        var limit = config.TryGetValue("limit", out var limitElement) ? limitElement.GetInt32() : 5;
        // For simplicity, return trending articles as related
        return await _articleService.GetTrendingArticlesAsync(limit);
    }
}
