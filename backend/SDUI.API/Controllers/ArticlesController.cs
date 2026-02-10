using Microsoft.AspNetCore.Mvc;
using SDUI.API.DTOs;
using SDUI.API.Services;

namespace SDUI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ArticlesController : ControllerBase
{
    private readonly IArticleService _articleService;

    public ArticlesController(IArticleService articleService)
    {
        _articleService = articleService;
    }

    /// <summary>
    /// Get all published articles with pagination
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<ArticleDto>>> GetArticles(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var articles = await _articleService.GetAllArticlesAsync(page, pageSize);
        return Ok(articles);
    }

    /// <summary>
    /// Get a single article by slug
    /// </summary>
    [HttpGet("{slug}")]
    public async Task<ActionResult<ArticleDetailDto>> GetArticle(string slug)
    {
        var article = await _articleService.GetArticleBySlugAsync(slug);
        if (article == null) return NotFound();
        
        await _articleService.IncrementViewCountAsync(article.Id);
        return Ok(article);
    }

    /// <summary>
    /// Get articles by category
    /// </summary>
    [HttpGet("category/{categorySlug}")]
    public async Task<ActionResult<List<ArticleDto>>> GetArticlesByCategory(
        string categorySlug,
        [FromQuery] int limit = 10)
    {
        var articles = await _articleService.GetArticlesByCategoryAsync(categorySlug, limit);
        return Ok(articles);
    }

    /// <summary>
    /// Get featured articles
    /// </summary>
    [HttpGet("featured")]
    public async Task<ActionResult<List<ArticleDto>>> GetFeaturedArticles([FromQuery] int limit = 5)
    {
        var articles = await _articleService.GetFeaturedArticlesAsync(limit);
        return Ok(articles);
    }

    /// <summary>
    /// Get breaking news articles
    /// </summary>
    [HttpGet("breaking")]
    public async Task<ActionResult<List<ArticleDto>>> GetBreakingNews([FromQuery] int limit = 5)
    {
        var articles = await _articleService.GetBreakingNewsAsync(limit);
        return Ok(articles);
    }

    /// <summary>
    /// Get trending articles
    /// </summary>
    [HttpGet("trending")]
    public async Task<ActionResult<List<ArticleDto>>> GetTrendingArticles([FromQuery] int limit = 10)
    {
        var articles = await _articleService.GetTrendingArticlesAsync(limit);
        return Ok(articles);
    }

    /// <summary>
    /// Get latest articles
    /// </summary>
    [HttpGet("latest")]
    public async Task<ActionResult<List<ArticleDto>>> GetLatestArticles([FromQuery] int limit = 10)
    {
        var articles = await _articleService.GetLatestArticlesAsync(limit);
        return Ok(articles);
    }

    /// <summary>
    /// Create a new article
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ArticleDto>> CreateArticle(
        [FromBody] CreateArticleDto dto,
        [FromQuery] int authorId = 1)
    {
        var article = await _articleService.CreateArticleAsync(dto, authorId);
        return CreatedAtAction(nameof(GetArticle), new { slug = article.Slug }, article);
    }

    /// <summary>
    /// Update an article
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateArticle(int id, [FromBody] UpdateArticleDto dto)
    {
        var article = await _articleService.UpdateArticleAsync(id, dto);
        if (article == null) return NotFound();
        return NoContent();
    }

    /// <summary>
    /// Delete an article
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteArticle(int id)
    {
        var result = await _articleService.DeleteArticleAsync(id);
        if (!result) return NotFound();
        return NoContent();
    }
}
