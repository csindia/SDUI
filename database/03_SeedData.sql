-- ============================================
-- SDUI News & Blogs Application
-- Seed Data Script
-- ============================================

USE SDUINewsDB;
GO

-- ============================================
-- Seed UI Component Types
-- ============================================
INSERT INTO UIComponentTypes (Name, Description, SchemaDefinition) VALUES
('HeroArticle', 'Large featured article banner with image background', '{"title":"string","subtitle":"string","imageUrl":"string","articleId":"number","action":"object"}'),
('ArticleCard', 'Standard article card with thumbnail', '{"articleId":"number","showImage":"boolean","showSummary":"boolean","showAuthor":"boolean","showDate":"boolean"}'),
('ArticleList', 'List or grid of article cards', '{"layout":"string","columns":"number","articleIds":"array","categoryId":"number","limit":"number","showPagination":"boolean"}'),
('CategoryTabs', 'Horizontal scrollable category tabs', '{"categories":"array","selectedCategoryId":"number","style":"string"}'),
('Carousel', 'Horizontal sliding content carousel', '{"items":"array","autoPlay":"boolean","interval":"number","showDots":"boolean","showArrows":"boolean"}'),
('Banner', 'Promotional or announcement banner', '{"title":"string","subtitle":"string","backgroundColor":"string","textColor":"string","action":"object","dismissible":"boolean"}'),
('AuthorCard', 'Author profile card', '{"authorId":"number","showBio":"boolean","showArticleCount":"boolean"}'),
('SectionHeader', 'Section title with optional action', '{"title":"string","subtitle":"string","action":"object","showDivider":"boolean"}'),
('SearchBar', 'Search input component', '{"placeholder":"string","showFilters":"boolean"}'),
('BreakingNews', 'Breaking news ticker/banner', '{"articles":"array","speed":"number","backgroundColor":"string"}'),
('RelatedArticles', 'Related articles section', '{"articleId":"number","limit":"number","layout":"string"}'),
('Newsletter', 'Newsletter subscription form', '{"title":"string","subtitle":"string","buttonText":"string"}'),
('AdBanner', 'Advertisement banner placeholder', '{"adId":"string","size":"string","position":"string"}'),
('Spacer', 'Empty space component', '{"height":"number"}'),
('Divider', 'Horizontal divider line', '{"color":"string","thickness":"number","margin":"number"}');

PRINT 'UI Component Types seeded successfully.';
GO

-- ============================================
-- Seed Users
-- ============================================
INSERT INTO Users (Username, Email, PasswordHash, FirstName, LastName, AvatarUrl, Bio, Role) VALUES
('admin', 'admin@sduinews.com', 'AQAAAAEAACcQAAAAEL2x...', 'Admin', 'User', '/assets/avatars/admin.png', 'System Administrator', 'Admin'),
('john.doe', 'john.doe@sduinews.com', 'AQAAAAEAACcQAAAAEL2x...', 'John', 'Doe', '/assets/avatars/john.png', 'Senior Tech Writer with 10+ years of experience covering emerging technologies.', 'Author'),
('jane.smith', 'jane.smith@sduinews.com', 'AQAAAAEAACcQAAAAEL2x...', 'Jane', 'Smith', '/assets/avatars/jane.png', 'Business analyst and financial correspondent.', 'Author'),
('mike.wilson', 'mike.wilson@sduinews.com', 'AQAAAAEAACcQAAAAEL2x...', 'Mike', 'Wilson', '/assets/avatars/mike.png', 'Sports enthusiast and columnist.', 'Author'),
('sarah.jones', 'sarah.jones@sduinews.com', 'AQAAAAEAACcQAAAAEL2x...', 'Sarah', 'Jones', '/assets/avatars/sarah.png', 'Entertainment and lifestyle editor.', 'Author');

PRINT 'Users seeded successfully.';
GO

-- ============================================
-- Seed Categories
-- ============================================
INSERT INTO Categories (Name, Slug, Description, IconName, Color, DisplayOrder) VALUES
('Technology', 'technology', 'Latest tech news, gadgets, and innovations', 'computer', '#3B82F6', 1),
('Business', 'business', 'Business news, markets, and economy', 'trending_up', '#10B981', 2),
('Sports', 'sports', 'Sports news and updates', 'sports_soccer', '#F59E0B', 3),
('Entertainment', 'entertainment', 'Movies, music, and celebrity news', 'movie', '#EC4899', 4),
('Science', 'science', 'Scientific discoveries and research', 'science', '#8B5CF6', 5),
('Health', 'health', 'Health and wellness news', 'favorite', '#EF4444', 6),
('Politics', 'politics', 'Political news and analysis', 'account_balance', '#6B7280', 7),
('World', 'world', 'International news', 'public', '#06B6D4', 8);

PRINT 'Categories seeded successfully.';
GO

-- ============================================
-- Seed Articles
-- ============================================
INSERT INTO Articles (Title, Slug, Summary, Content, FeaturedImageUrl, ThumbnailUrl, AuthorId, CategoryId, Tags, Status, IsFeatured, IsBreakingNews, ViewCount, ReadTimeMinutes, PublishedAt) VALUES
('The Future of AI: What to Expect in 2026', 'future-of-ai-2026', 'Artificial Intelligence continues to reshape industries. Here is what experts predict for the coming year.', '<p>Artificial Intelligence has made remarkable strides in recent years, and 2026 promises to be another transformative year...</p><p>Key trends include:</p><ul><li>Advanced natural language processing</li><li>AI-powered automation</li><li>Ethical AI frameworks</li></ul>', '/assets/images/ai-future.jpg', '/assets/thumbnails/ai-future-thumb.jpg', 2, 1, 'AI,Technology,Future,Innovation', 'Published', 1, 0, 15420, 8, GETUTCDATE()),

('Global Markets Rally Amid Economic Optimism', 'global-markets-rally-2026', 'Stock markets worldwide see significant gains as economic indicators point to growth.', '<p>Global financial markets experienced a significant rally today as positive economic data from major economies boosted investor confidence...</p>', '/assets/images/markets.jpg', '/assets/thumbnails/markets-thumb.jpg', 3, 2, 'Markets,Economy,Stocks,Finance', 'Published', 1, 0, 8930, 5, GETUTCDATE()),

('Championship Finals: A Night to Remember', 'championship-finals-recap', 'Recap of the thrilling championship finals that kept fans on the edge of their seats.', '<p>In what will be remembered as one of the greatest finals in recent history, the championship game delivered non-stop action...</p>', '/assets/images/championship.jpg', '/assets/thumbnails/championship-thumb.jpg', 4, 3, 'Sports,Championship,Finals', 'Published', 0, 0, 22100, 6, GETUTCDATE()),

('Breakthrough in Renewable Energy Storage', 'renewable-energy-breakthrough', 'Scientists announce major advancement in battery technology for renewable energy storage.', '<p>A team of researchers has announced a significant breakthrough in energy storage technology that could revolutionize the renewable energy sector...</p>', '/assets/images/energy.jpg', '/assets/thumbnails/energy-thumb.jpg', 2, 5, 'Science,Energy,Innovation,Climate', 'Published', 1, 0, 12500, 7, GETUTCDATE()),

('New Streaming Platform Launches with Exclusive Content', 'new-streaming-platform-launch', 'Major entertainment company unveils new streaming service with star-studded original content.', '<p>The entertainment industry welcomes a new player as a major studio launches its highly anticipated streaming platform...</p>', '/assets/images/streaming.jpg', '/assets/thumbnails/streaming-thumb.jpg', 5, 4, 'Entertainment,Streaming,Movies,TV', 'Published', 0, 0, 9800, 4, GETUTCDATE()),

('Health Experts Recommend New Wellness Guidelines', 'new-wellness-guidelines-2026', 'Updated health recommendations focus on holistic approaches to wellness and preventive care.', '<p>Leading health organizations have released updated wellness guidelines that emphasize a more holistic approach to health...</p>', '/assets/images/health.jpg', '/assets/thumbnails/health-thumb.jpg', 3, 6, 'Health,Wellness,Lifestyle', 'Published', 0, 0, 7650, 5, GETUTCDATE()),

('Tech Giants Announce Revolutionary Smartphone Features', 'revolutionary-smartphone-features', 'Breaking: Major tech companies reveal next-generation smartphone capabilities at annual summit.', '<p>At the annual technology summit, leading smartphone manufacturers unveiled groundbreaking features that promise to transform mobile computing...</p>', '/assets/images/smartphone.jpg', '/assets/thumbnails/smartphone-thumb.jpg', 2, 1, 'Technology,Smartphones,Innovation,Gadgets', 'Published', 0, 1, 18900, 6, DATEADD(HOUR, -2, GETUTCDATE())),

('International Climate Summit Reaches Historic Agreement', 'climate-summit-agreement', 'World leaders commit to ambitious climate targets in landmark international accord.', '<p>In a historic moment for global climate action, representatives from over 190 countries have agreed to a comprehensive climate accord...</p>', '/assets/images/climate.jpg', '/assets/thumbnails/climate-thumb.jpg', 3, 8, 'World,Climate,Politics,Environment', 'Published', 1, 1, 25000, 9, DATEADD(HOUR, -1, GETUTCDATE()));

PRINT 'Articles seeded successfully.';
GO

-- ============================================
-- Seed UI Screens
-- ============================================
INSERT INTO UIScreens (Name, Route, Title, Description) VALUES
('Home', '/', 'SDUI News - Home', 'Main landing page with featured content'),
('Category', '/category/:slug', 'Category Articles', 'Articles filtered by category'),
('Article Detail', '/article/:slug', 'Article', 'Full article view'),
('Search', '/search', 'Search Results', 'Search results page'),
('Bookmarks', '/bookmarks', 'My Bookmarks', 'User saved articles'),
('Profile', '/profile', 'My Profile', 'User profile page');

PRINT 'UI Screens seeded successfully.';
GO

-- ============================================
-- Seed UI Screen Components for Home Page
-- ============================================
DECLARE @HomeScreenId INT = (SELECT Id FROM UIScreens WHERE Route = '/');
DECLARE @HeroArticleTypeId INT = (SELECT Id FROM UIComponentTypes WHERE Name = 'HeroArticle');
DECLARE @BreakingNewsTypeId INT = (SELECT Id FROM UIComponentTypes WHERE Name = 'BreakingNews');
DECLARE @CategoryTabsTypeId INT = (SELECT Id FROM UIComponentTypes WHERE Name = 'CategoryTabs');
DECLARE @SectionHeaderTypeId INT = (SELECT Id FROM UIComponentTypes WHERE Name = 'SectionHeader');
DECLARE @ArticleListTypeId INT = (SELECT Id FROM UIComponentTypes WHERE Name = 'ArticleList');
DECLARE @CarouselTypeId INT = (SELECT Id FROM UIComponentTypes WHERE Name = 'Carousel');
DECLARE @BannerTypeId INT = (SELECT Id FROM UIComponentTypes WHERE Name = 'Banner');
DECLARE @SpacerTypeId INT = (SELECT Id FROM UIComponentTypes WHERE Name = 'Spacer');
DECLARE @NewsletterTypeId INT = (SELECT Id FROM UIComponentTypes WHERE Name = 'Newsletter');

INSERT INTO UIScreenComponents (ScreenId, ComponentTypeId, ComponentConfig, DisplayOrder) VALUES
(@HomeScreenId, @BreakingNewsTypeId, '{"dataSource":"breaking","speed":50,"backgroundColor":"#DC2626"}', 1),
(@HomeScreenId, @SpacerTypeId, '{"height":16}', 2),
(@HomeScreenId, @CategoryTabsTypeId, '{"dataSource":"allCategories","style":"pills","showAll":true}', 3),
(@HomeScreenId, @SpacerTypeId, '{"height":24}', 4),
(@HomeScreenId, @HeroArticleTypeId, '{"dataSource":"featuredArticle","showGradient":true,"height":400}', 5),
(@HomeScreenId, @SpacerTypeId, '{"height":32}', 6),
(@HomeScreenId, @SectionHeaderTypeId, '{"title":"Trending Now","subtitle":"Most popular stories","action":{"type":"navigate","route":"/trending"}}', 7),
(@HomeScreenId, @CarouselTypeId, '{"dataSource":"trendingArticles","limit":5,"autoPlay":true,"interval":5000,"showDots":true}', 8),
(@HomeScreenId, @SpacerTypeId, '{"height":32}', 9),
(@HomeScreenId, @SectionHeaderTypeId, '{"title":"Latest News","action":{"type":"navigate","route":"/latest"}}', 10),
(@HomeScreenId, @ArticleListTypeId, '{"dataSource":"latestArticles","layout":"grid","columns":2,"limit":6,"showPagination":false}', 11),
(@HomeScreenId, @SpacerTypeId, '{"height":24}', 12),
(@HomeScreenId, @BannerTypeId, '{"title":"Download Our App","subtitle":"Get news on the go","backgroundColor":"#3B82F6","textColor":"#FFFFFF","action":{"type":"external","url":"https://app.sduinews.com"},"dismissible":true}', 13),
(@HomeScreenId, @SpacerTypeId, '{"height":32}', 14),
(@HomeScreenId, @SectionHeaderTypeId, '{"title":"Technology","action":{"type":"navigate","route":"/category/technology"}}', 15),
(@HomeScreenId, @ArticleListTypeId, '{"dataSource":"categoryArticles","categorySlug":"technology","layout":"list","limit":4}', 16),
(@HomeScreenId, @SpacerTypeId, '{"height":32}', 17),
(@HomeScreenId, @SectionHeaderTypeId, '{"title":"Business & Finance","action":{"type":"navigate","route":"/category/business"}}', 18),
(@HomeScreenId, @ArticleListTypeId, '{"dataSource":"categoryArticles","categorySlug":"business","layout":"grid","columns":2,"limit":4}', 19),
(@HomeScreenId, @SpacerTypeId, '{"height":32}', 20),
(@HomeScreenId, @NewsletterTypeId, '{"title":"Stay Updated","subtitle":"Subscribe to our newsletter for daily news digest","buttonText":"Subscribe"}', 21);

PRINT 'UI Screen Components seeded successfully.';
GO

-- ============================================
-- Seed UI Templates
-- ============================================
INSERT INTO UITemplates (Name, Description, ComponentTypeId, TemplateConfig, IsDefault) VALUES
('Default Hero', 'Standard hero article layout', (SELECT Id FROM UIComponentTypes WHERE Name = 'HeroArticle'), '{"showGradient":true,"height":400,"titleSize":"large","showCategory":true,"showAuthor":true,"showDate":true}', 1),
('Compact Hero', 'Smaller hero for secondary features', (SELECT Id FROM UIComponentTypes WHERE Name = 'HeroArticle'), '{"showGradient":true,"height":250,"titleSize":"medium","showCategory":true,"showAuthor":false,"showDate":true}', 0),
('Grid Article List', 'Two-column grid layout', (SELECT Id FROM UIComponentTypes WHERE Name = 'ArticleList'), '{"layout":"grid","columns":2,"showImage":true,"showSummary":true,"showAuthor":true,"showDate":true}', 1),
('List Article List', 'Single column list layout', (SELECT Id FROM UIComponentTypes WHERE Name = 'ArticleList'), '{"layout":"list","showImage":true,"showSummary":true,"showAuthor":true,"showDate":true}', 0),
('Compact Article List', 'Minimal list without images', (SELECT Id FROM UIComponentTypes WHERE Name = 'ArticleList'), '{"layout":"compact","showImage":false,"showSummary":false,"showAuthor":false,"showDate":true}', 0);

PRINT 'UI Templates seeded successfully.';
GO

PRINT '';
PRINT '============================================';
PRINT 'All seed data inserted successfully!';
PRINT '============================================';
