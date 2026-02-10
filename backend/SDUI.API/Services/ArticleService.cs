using Microsoft.EntityFrameworkCore;
using SDUI.API.Data;
using SDUI.API.DTOs;
using SDUI.API.Models;
using System.Text.Json;

namespace SDUI.API.Services;

public interface IArticleService
{
    Task<List<ArticleDto>> GetAllArticlesAsync(int page = 1, int pageSize = 10);
    Task<ArticleDetailDto?> GetArticleBySlugAsync(string slug);
    Task<List<ArticleDto>> GetArticlesByCategoryAsync(string categorySlug, int limit = 10);
    Task<List<ArticleDto>> GetFeaturedArticlesAsync(int limit = 5);
    Task<List<ArticleDto>> GetBreakingNewsAsync(int limit = 5);
    Task<List<ArticleDto>> GetTrendingArticlesAsync(int limit = 10);
    Task<List<ArticleDto>> GetLatestArticlesAsync(int limit = 10);
    Task<ArticleDto?> GetFeaturedArticleAsync();
    Task<Article> CreateArticleAsync(CreateArticleDto dto, int authorId);
    Task<Article?> UpdateArticleAsync(int id, UpdateArticleDto dto);
    Task<bool> DeleteArticleAsync(int id);
    Task IncrementViewCountAsync(int id);
}

public class ArticleService : IArticleService
{
    private readonly SDUIDbContext _context;

    public ArticleService(SDUIDbContext context)
    {
        _context = context;
    }

    public async Task<List<ArticleDto>> GetAllArticlesAsync(int page = 1, int pageSize = 10)
    {
        return await _context.Articles
            .Where(a => a.Status == "Published")
            .OrderByDescending(a => a.PublishedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => MapToDto(a))
            .ToListAsync();
    }

    public async Task<ArticleDetailDto?> GetArticleBySlugAsync(string slug)
    {
        var article = await _context.Articles
            .Include(a => a.Author)
            .Include(a => a.Category)
            .Include(a => a.Comments.Where(c => c.IsApproved && c.ParentCommentId == null))
                .ThenInclude(c => c.User)
            .Include(a => a.Comments.Where(c => c.IsApproved && c.ParentCommentId == null))
                .ThenInclude(c => c.Replies.Where(r => r.IsApproved))
                    .ThenInclude(r => r.User)
            .FirstOrDefaultAsync(a => a.Slug == slug && a.Status == "Published");

        if (article == null) return null;

        return new ArticleDetailDto(
            article.Id,
            article.Title,
            article.Slug,
            article.Summary,
            article.Content,
            article.FeaturedImageUrl,
            article.ThumbnailUrl,
            MapAuthor(article.Author),
            MapCategory(article.Category),
            article.Tags,
            article.ViewCount,
            article.LikeCount,
            article.CommentCount,
            article.ReadTimeMinutes,
            article.PublishedAt,
            article.Comments.Where(c => c.ParentCommentId == null).Select(c => MapComment(c)).ToList()
        );
    }

    public async Task<List<ArticleDto>> GetArticlesByCategoryAsync(string categorySlug, int limit = 10)
    {
        return await _context.Articles
            .Include(a => a.Author)
            .Include(a => a.Category)
            .Where(a => a.Category.Slug == categorySlug && a.Status == "Published")
            .OrderByDescending(a => a.PublishedAt)
            .Take(limit)
            .Select(a => MapToDto(a))
            .ToListAsync();
    }

    public async Task<List<ArticleDto>> GetFeaturedArticlesAsync(int limit = 5)
    {
        return await _context.Articles
            .Include(a => a.Author)
            .Include(a => a.Category)
            .Where(a => a.IsFeatured && a.Status == "Published")
            .OrderByDescending(a => a.PublishedAt)
            .Take(limit)
            .Select(a => MapToDto(a))
            .ToListAsync();
    }

    public async Task<List<ArticleDto>> GetBreakingNewsAsync(int limit = 5)
    {
        return await _context.Articles
            .Include(a => a.Author)
            .Include(a => a.Category)
            .Where(a => a.IsBreakingNews && a.Status == "Published")
            .OrderByDescending(a => a.PublishedAt)
            .Take(limit)
            .Select(a => MapToDto(a))
            .ToListAsync();
    }

    public async Task<List<ArticleDto>> GetTrendingArticlesAsync(int limit = 10)
    {
        return await _context.Articles
            .Include(a => a.Author)
            .Include(a => a.Category)
            .Where(a => a.Status == "Published")
            .OrderByDescending(a => a.ViewCount)
            .Take(limit)
            .Select(a => MapToDto(a))
            .ToListAsync();
    }

    public async Task<List<ArticleDto>> GetLatestArticlesAsync(int limit = 10)
    {
        return await _context.Articles
            .Include(a => a.Author)
            .Include(a => a.Category)
            .Where(a => a.Status == "Published")
            .OrderByDescending(a => a.PublishedAt)
            .Take(limit)
            .Select(a => MapToDto(a))
            .ToListAsync();
    }

    public async Task<ArticleDto?> GetFeaturedArticleAsync()
    {
        var article = await _context.Articles
            .Include(a => a.Author)
            .Include(a => a.Category)
            .Where(a => a.IsFeatured && a.Status == "Published")
            .OrderByDescending(a => a.PublishedAt)
            .FirstOrDefaultAsync();

        return article != null ? MapToDto(article) : null;
    }

    public async Task<Article> CreateArticleAsync(CreateArticleDto dto, int authorId)
    {
        var article = new Article
        {
            Title = dto.Title,
            Slug = GenerateSlug(dto.Title),
            Summary = dto.Summary,
            Content = dto.Content,
            FeaturedImageUrl = dto.FeaturedImageUrl,
            ThumbnailUrl = dto.ThumbnailUrl,
            AuthorId = authorId,
            CategoryId = dto.CategoryId,
            Tags = dto.Tags,
            Status = "Draft"
        };

        _context.Articles.Add(article);
        await _context.SaveChangesAsync();
        return article;
    }

    public async Task<Article?> UpdateArticleAsync(int id, UpdateArticleDto dto)
    {
        var article = await _context.Articles.FindAsync(id);
        if (article == null) return null;

        article.Title = dto.Title;
        article.Summary = dto.Summary;
        article.Content = dto.Content;
        article.FeaturedImageUrl = dto.FeaturedImageUrl;
        article.ThumbnailUrl = dto.ThumbnailUrl;
        article.CategoryId = dto.CategoryId;
        article.Tags = dto.Tags;
        article.Status = dto.Status;
        article.IsFeatured = dto.IsFeatured;
        article.IsBreakingNews = dto.IsBreakingNews;
        article.UpdatedAt = DateTime.UtcNow;

        if (dto.Status == "Published" && article.PublishedAt == null)
        {
            article.PublishedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
        return article;
    }

    public async Task<bool> DeleteArticleAsync(int id)
    {
        var article = await _context.Articles.FindAsync(id);
        if (article == null) return false;

        _context.Articles.Remove(article);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task IncrementViewCountAsync(int id)
    {
        var article = await _context.Articles.FindAsync(id);
        if (article != null)
        {
            article.ViewCount++;
            await _context.SaveChangesAsync();
        }
    }

    private static string GenerateSlug(string title)
    {
        return title.ToLower()
            .Replace(" ", "-")
            .Replace("'", "")
            .Replace("\"", "")
            + "-" + Guid.NewGuid().ToString("N")[..8];
    }

    private static ArticleDto MapToDto(Article a) => new(
        a.Id,
        a.Title,
        a.Slug,
        a.Summary,
        a.FeaturedImageUrl,
        a.ThumbnailUrl,
        MapAuthor(a.Author),
        MapCategory(a.Category),
        a.Tags,
        a.ViewCount,
        a.LikeCount,
        a.CommentCount,
        a.ReadTimeMinutes,
        a.PublishedAt
    );

    private static AuthorDto MapAuthor(User u) => new(
        u.Id,
        u.Username,
        u.FirstName,
        u.LastName,
        u.AvatarUrl,
        u.Bio
    );

    private static CategoryDto MapCategory(Category c) => new(
        c.Id,
        c.Name,
        c.Slug,
        c.Description,
        c.IconName,
        c.Color
    );

    private static CommentDto MapComment(Comment c) => new(
        c.Id,
        c.Content,
        MapAuthor(c.User),
        c.LikeCount,
        c.CreatedAt,
        c.Replies?.Select(r => MapComment(r)).ToList()
    );
}
