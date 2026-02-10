// ============================================
// Article Interfaces
// ============================================
export interface Article {
  id: number;
  title: string;
  slug: string;
  summary?: string;
  featuredImageUrl?: string;
  thumbnailUrl?: string;
  author: Author;
  category: Category;
  tags?: string;
  viewCount: number;
  likeCount: number;
  commentCount: number;
  readTimeMinutes: number;
  publishedAt?: string;
}

export interface ArticleDetail extends Article {
  content: string;
  comments: Comment[];
}

// ============================================
// Author Interface
// ============================================
export interface Author {
  id: number;
  username: string;
  firstName?: string;
  lastName?: string;
  avatarUrl?: string;
  bio?: string;
}

// ============================================
// Category Interface
// ============================================
export interface Category {
  id: number;
  name: string;
  slug: string;
  description?: string;
  iconName?: string;
  color?: string;
}

// ============================================
// Comment Interface
// ============================================
export interface Comment {
  id: number;
  content: string;
  user: Author;
  likeCount: number;
  createdAt: string;
  replies?: Comment[];
}

// ============================================
// SDUI Interfaces
// ============================================
export interface UIScreen {
  name: string;
  route: string;
  title?: string;
  components: UIComponent[];
}

export interface UIComponent {
  type: string;
  displayOrder: number;
  config: any;
  data?: any;
}

export interface UIComponentType {
  id: number;
  name: string;
  description?: string;
  schemaDefinition?: string;
}

export interface UITemplate {
  id: number;
  name: string;
  description?: string;
  componentType: string;
  templateConfig: any;
  isDefault: boolean;
}

// ============================================
// Action Interface (for navigation/interactions)
// ============================================
export interface UIAction {
  type: 'navigate' | 'external' | 'api' | 'dismiss';
  route?: string;
  url?: string;
  params?: { [key: string]: any };
}
