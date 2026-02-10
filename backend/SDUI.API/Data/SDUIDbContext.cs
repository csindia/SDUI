using Microsoft.EntityFrameworkCore;
using SDUI.API.Models;

namespace SDUI.API.Data;

public class SDUIDbContext : DbContext
{
    public SDUIDbContext(DbContextOptions<SDUIDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Article> Articles { get; set; }
    public DbSet<Comment> Comments { get; set; }
    public DbSet<Bookmark> Bookmarks { get; set; }
    public DbSet<ArticleLike> ArticleLikes { get; set; }
    public DbSet<UIComponentType> UIComponentTypes { get; set; }
    public DbSet<UIScreen> UIScreens { get; set; }
    public DbSet<UIScreenComponent> UIScreenComponents { get; set; }
    public DbSet<UITemplate> UITemplates { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
        });

        // Category configuration
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasIndex(e => e.Name).IsUnique();
            entity.HasIndex(e => e.Slug).IsUnique();
            
            entity.HasOne(e => e.ParentCategory)
                .WithMany(e => e.SubCategories)
                .HasForeignKey(e => e.ParentCategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Article configuration
        modelBuilder.Entity<Article>(entity =>
        {
            entity.HasIndex(e => e.Slug).IsUnique();
            entity.HasIndex(e => e.CategoryId);
            entity.HasIndex(e => e.AuthorId);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.PublishedAt);
            entity.HasIndex(e => e.IsFeatured);

            entity.HasOne(e => e.Author)
                .WithMany(e => e.Articles)
                .HasForeignKey(e => e.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Category)
                .WithMany(e => e.Articles)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Comment configuration
        modelBuilder.Entity<Comment>(entity =>
        {
            entity.HasIndex(e => e.ArticleId);

            entity.HasOne(e => e.Article)
                .WithMany(e => e.Comments)
                .HasForeignKey(e => e.ArticleId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.User)
                .WithMany(e => e.Comments)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.ParentComment)
                .WithMany(e => e.Replies)
                .HasForeignKey(e => e.ParentCommentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Bookmark configuration
        modelBuilder.Entity<Bookmark>(entity =>
        {
            entity.HasIndex(e => new { e.UserId, e.ArticleId }).IsUnique();

            entity.HasOne(e => e.User)
                .WithMany(e => e.Bookmarks)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Article)
                .WithMany(e => e.Bookmarks)
                .HasForeignKey(e => e.ArticleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // ArticleLike configuration
        modelBuilder.Entity<ArticleLike>(entity =>
        {
            entity.HasIndex(e => new { e.UserId, e.ArticleId }).IsUnique();

            entity.HasOne(e => e.User)
                .WithMany(e => e.Likes)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Article)
                .WithMany(e => e.Likes)
                .HasForeignKey(e => e.ArticleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // UIComponentType configuration
        modelBuilder.Entity<UIComponentType>(entity =>
        {
            entity.HasIndex(e => e.Name).IsUnique();
        });

        // UIScreen configuration
        modelBuilder.Entity<UIScreen>(entity =>
        {
            entity.HasIndex(e => e.Route).IsUnique();
        });

        // UIScreenComponent configuration
        modelBuilder.Entity<UIScreenComponent>(entity =>
        {
            entity.HasIndex(e => e.ScreenId);

            entity.HasOne(e => e.Screen)
                .WithMany(e => e.Components)
                .HasForeignKey(e => e.ScreenId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.ComponentType)
                .WithMany(e => e.ScreenComponents)
                .HasForeignKey(e => e.ComponentTypeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // UITemplate configuration
        modelBuilder.Entity<UITemplate>(entity =>
        {
            entity.HasOne(e => e.ComponentType)
                .WithMany(e => e.Templates)
                .HasForeignKey(e => e.ComponentTypeId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
