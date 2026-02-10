-- ============================================
-- SDUI News & Blogs Application
-- Table Creation Script
-- ============================================

USE SDUINewsDB;
GO

-- ============================================
-- Users Table
-- ============================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
BEGIN
    CREATE TABLE Users (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(100) NOT NULL UNIQUE,
        Email NVARCHAR(255) NOT NULL UNIQUE,
        PasswordHash NVARCHAR(500) NOT NULL,
        FirstName NVARCHAR(100),
        LastName NVARCHAR(100),
        AvatarUrl NVARCHAR(500),
        Bio NVARCHAR(1000),
        Role NVARCHAR(50) DEFAULT 'User', -- Admin, Author, User
        IsActive BIT DEFAULT 1,
        CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 DEFAULT GETUTCDATE()
    );
    PRINT 'Table Users created successfully.';
END
GO

-- ============================================
-- Categories Table
-- ============================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Categories' AND xtype='U')
BEGIN
    CREATE TABLE Categories (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL UNIQUE,
        Slug NVARCHAR(100) NOT NULL UNIQUE,
        Description NVARCHAR(500),
        IconName NVARCHAR(100),
        Color NVARCHAR(20),
        ParentCategoryId INT NULL,
        DisplayOrder INT DEFAULT 0,
        IsActive BIT DEFAULT 1,
        CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 DEFAULT GETUTCDATE(),
        FOREIGN KEY (ParentCategoryId) REFERENCES Categories(Id)
    );
    PRINT 'Table Categories created successfully.';
END
GO

-- ============================================
-- Articles Table
-- ============================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Articles' AND xtype='U')
BEGIN
    CREATE TABLE Articles (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Title NVARCHAR(500) NOT NULL,
        Slug NVARCHAR(500) NOT NULL UNIQUE,
        Summary NVARCHAR(1000),
        Content NVARCHAR(MAX) NOT NULL,
        FeaturedImageUrl NVARCHAR(500),
        ThumbnailUrl NVARCHAR(500),
        AuthorId INT NOT NULL,
        CategoryId INT NOT NULL,
        Tags NVARCHAR(500), -- Comma-separated tags
        Status NVARCHAR(50) DEFAULT 'Draft', -- Draft, Published, Archived
        IsFeatured BIT DEFAULT 0,
        IsBreakingNews BIT DEFAULT 0,
        ViewCount INT DEFAULT 0,
        LikeCount INT DEFAULT 0,
        CommentCount INT DEFAULT 0,
        ReadTimeMinutes INT DEFAULT 5,
        PublishedAt DATETIME2 NULL,
        CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 DEFAULT GETUTCDATE(),
        FOREIGN KEY (AuthorId) REFERENCES Users(Id),
        FOREIGN KEY (CategoryId) REFERENCES Categories(Id)
    );
    PRINT 'Table Articles created successfully.';
END
GO

-- ============================================
-- Comments Table
-- ============================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Comments' AND xtype='U')
BEGIN
    CREATE TABLE Comments (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        ArticleId INT NOT NULL,
        UserId INT NOT NULL,
        ParentCommentId INT NULL,
        Content NVARCHAR(2000) NOT NULL,
        LikeCount INT DEFAULT 0,
        IsApproved BIT DEFAULT 1,
        CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 DEFAULT GETUTCDATE(),
        FOREIGN KEY (ArticleId) REFERENCES Articles(Id) ON DELETE CASCADE,
        FOREIGN KEY (UserId) REFERENCES Users(Id),
        FOREIGN KEY (ParentCommentId) REFERENCES Comments(Id)
    );
    PRINT 'Table Comments created successfully.';
END
GO

-- ============================================
-- UI Component Types Table
-- ============================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='UIComponentTypes' AND xtype='U')
BEGIN
    CREATE TABLE UIComponentTypes (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL UNIQUE,
        Description NVARCHAR(500),
        SchemaDefinition NVARCHAR(MAX), -- JSON schema for component props
        IsActive BIT DEFAULT 1,
        CreatedAt DATETIME2 DEFAULT GETUTCDATE()
    );
    PRINT 'Table UIComponentTypes created successfully.';
END
GO

-- ============================================
-- UI Screens Table
-- ============================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='UIScreens' AND xtype='U')
BEGIN
    CREATE TABLE UIScreens (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        Route NVARCHAR(200) NOT NULL UNIQUE,
        Title NVARCHAR(200),
        Description NVARCHAR(500),
        IsActive BIT DEFAULT 1,
        CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 DEFAULT GETUTCDATE()
    );
    PRINT 'Table UIScreens created successfully.';
END
GO

-- ============================================
-- UI Screen Components Table (Links screens to components)
-- ============================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='UIScreenComponents' AND xtype='U')
BEGIN
    CREATE TABLE UIScreenComponents (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        ScreenId INT NOT NULL,
        ComponentTypeId INT NOT NULL,
        ComponentConfig NVARCHAR(MAX) NOT NULL, -- JSON configuration
        DisplayOrder INT DEFAULT 0,
        IsVisible BIT DEFAULT 1,
        VisibilityCondition NVARCHAR(500), -- Condition for showing component
        CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 DEFAULT GETUTCDATE(),
        FOREIGN KEY (ScreenId) REFERENCES UIScreens(Id) ON DELETE CASCADE,
        FOREIGN KEY (ComponentTypeId) REFERENCES UIComponentTypes(Id)
    );
    PRINT 'Table UIScreenComponents created successfully.';
END
GO

-- ============================================
-- UI Templates Table (Reusable component configurations)
-- ============================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='UITemplates' AND xtype='U')
BEGIN
    CREATE TABLE UITemplates (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        Description NVARCHAR(500),
        ComponentTypeId INT NOT NULL,
        TemplateConfig NVARCHAR(MAX) NOT NULL, -- JSON template
        IsDefault BIT DEFAULT 0,
        CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 DEFAULT GETUTCDATE(),
        FOREIGN KEY (ComponentTypeId) REFERENCES UIComponentTypes(Id)
    );
    PRINT 'Table UITemplates created successfully.';
END
GO

-- ============================================
-- Bookmarks Table
-- ============================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Bookmarks' AND xtype='U')
BEGIN
    CREATE TABLE Bookmarks (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        UserId INT NOT NULL,
        ArticleId INT NOT NULL,
        CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
        FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
        FOREIGN KEY (ArticleId) REFERENCES Articles(Id) ON DELETE CASCADE,
        UNIQUE(UserId, ArticleId)
    );
    PRINT 'Table Bookmarks created successfully.';
END
GO

-- ============================================
-- Article Likes Table
-- ============================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='ArticleLikes' AND xtype='U')
BEGIN
    CREATE TABLE ArticleLikes (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        UserId INT NOT NULL,
        ArticleId INT NOT NULL,
        CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
        FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
        FOREIGN KEY (ArticleId) REFERENCES Articles(Id) ON DELETE CASCADE,
        UNIQUE(UserId, ArticleId)
    );
    PRINT 'Table ArticleLikes created successfully.';
END
GO

-- ============================================
-- Create Indexes for Performance
-- ============================================
CREATE NONCLUSTERED INDEX IX_Articles_CategoryId ON Articles(CategoryId);
CREATE NONCLUSTERED INDEX IX_Articles_AuthorId ON Articles(AuthorId);
CREATE NONCLUSTERED INDEX IX_Articles_Status ON Articles(Status);
CREATE NONCLUSTERED INDEX IX_Articles_PublishedAt ON Articles(PublishedAt DESC);
CREATE NONCLUSTERED INDEX IX_Articles_IsFeatured ON Articles(IsFeatured) WHERE IsFeatured = 1;
CREATE NONCLUSTERED INDEX IX_Comments_ArticleId ON Comments(ArticleId);
CREATE NONCLUSTERED INDEX IX_UIScreenComponents_ScreenId ON UIScreenComponents(ScreenId);

PRINT 'All indexes created successfully.';
GO
