namespace SDUI.API.DTOs;

// ============================================
// Article DTOs
// ============================================
public record ArticleDto(
    int Id,
    string Title,
    string Slug,
    string? Summary,
    string? FeaturedImageUrl,
    string? ThumbnailUrl,
    AuthorDto Author,
    CategoryDto Category,
    string? Tags,
    int ViewCount,
    int LikeCount,
    int CommentCount,
    int ReadTimeMinutes,
    DateTime? PublishedAt
);

public record ArticleDetailDto(
    int Id,
    string Title,
    string Slug,
    string? Summary,
    string Content,
    string? FeaturedImageUrl,
    string? ThumbnailUrl,
    AuthorDto Author,
    CategoryDto Category,
    string? Tags,
    int ViewCount,
    int LikeCount,
    int CommentCount,
    int ReadTimeMinutes,
    DateTime? PublishedAt,
    List<CommentDto> Comments
);

public record CreateArticleDto(
    string Title,
    string? Summary,
    string Content,
    string? FeaturedImageUrl,
    string? ThumbnailUrl,
    int CategoryId,
    string? Tags
);

public record UpdateArticleDto(
    string Title,
    string? Summary,
    string Content,
    string? FeaturedImageUrl,
    string? ThumbnailUrl,
    int CategoryId,
    string? Tags,
    string Status,
    bool IsFeatured,
    bool IsBreakingNews
);

// ============================================
// Author/User DTOs
// ============================================
public record AuthorDto(
    int Id,
    string Username,
    string? FirstName,
    string? LastName,
    string? AvatarUrl,
    string? Bio
);

public record UserDto(
    int Id,
    string Username,
    string Email,
    string? FirstName,
    string? LastName,
    string? AvatarUrl,
    string? Bio,
    string Role,
    DateTime CreatedAt
);

// ============================================
// Category DTOs
// ============================================
public record CategoryDto(
    int Id,
    string Name,
    string Slug,
    string? Description,
    string? IconName,
    string? Color
);

public record CreateCategoryDto(
    string Name,
    string? Description,
    string? IconName,
    string? Color,
    int? ParentCategoryId
);

// ============================================
// Comment DTOs
// ============================================
public record CommentDto(
    int Id,
    string Content,
    AuthorDto User,
    int LikeCount,
    DateTime CreatedAt,
    List<CommentDto>? Replies
);

public record CreateCommentDto(
    int ArticleId,
    string Content,
    int? ParentCommentId
);

// ============================================
// SDUI DTOs
// ============================================
public record UIScreenDto(
    string Name,
    string Route,
    string? Title,
    List<UIComponentDto> Components
);

public record UIComponentDto(
    string Type,
    int DisplayOrder,
    object Config,
    object? Data
);

public record UIComponentTypeDto(
    int Id,
    string Name,
    string? Description,
    string? SchemaDefinition
);

public record UITemplateDto(
    int Id,
    string Name,
    string? Description,
    string ComponentType,
    object TemplateConfig,
    bool IsDefault
);

// ============================================
// Action DTOs (for SDUI navigation/actions)
// ============================================
public record UIActionDto(
    string Type,
    string? Route,
    string? Url,
    Dictionary<string, object>? Params
);
