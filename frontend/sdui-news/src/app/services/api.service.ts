import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Article, ArticleDetail, Category, UIScreen, UIComponentType, UITemplate } from '../models/interfaces';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ApiService {
  private apiUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  // ============================================
  // SDUI Endpoints
  // ============================================
  
  /**
   * Get the UI schema for a specific route
   * This is the main SDUI endpoint
   */
  getScreen(route: string = '/'): Observable<UIScreen> {
    return this.http.get<UIScreen>(`${this.apiUrl}/sdui/screen`, {
      params: { route }
    });
  }

  getComponentTypes(): Observable<UIComponentType[]> {
    return this.http.get<UIComponentType[]>(`${this.apiUrl}/sdui/components`);
  }

  getTemplates(): Observable<UITemplate[]> {
    return this.http.get<UITemplate[]>(`${this.apiUrl}/sdui/templates`);
  }

  // ============================================
  // Article Endpoints
  // ============================================
  
  getArticles(page: number = 1, pageSize: number = 10): Observable<Article[]> {
    return this.http.get<Article[]>(`${this.apiUrl}/articles`, {
      params: { page: page.toString(), pageSize: pageSize.toString() }
    });
  }

  getArticle(slug: string): Observable<ArticleDetail> {
    return this.http.get<ArticleDetail>(`${this.apiUrl}/articles/${slug}`);
  }

  getArticlesByCategory(categorySlug: string, limit: number = 10): Observable<Article[]> {
    return this.http.get<Article[]>(`${this.apiUrl}/articles/category/${categorySlug}`, {
      params: { limit: limit.toString() }
    });
  }

  getFeaturedArticles(limit: number = 5): Observable<Article[]> {
    return this.http.get<Article[]>(`${this.apiUrl}/articles/featured`, {
      params: { limit: limit.toString() }
    });
  }

  getBreakingNews(limit: number = 5): Observable<Article[]> {
    return this.http.get<Article[]>(`${this.apiUrl}/articles/breaking`, {
      params: { limit: limit.toString() }
    });
  }

  getTrendingArticles(limit: number = 10): Observable<Article[]> {
    return this.http.get<Article[]>(`${this.apiUrl}/articles/trending`, {
      params: { limit: limit.toString() }
    });
  }

  getLatestArticles(limit: number = 10): Observable<Article[]> {
    return this.http.get<Article[]>(`${this.apiUrl}/articles/latest`, {
      params: { limit: limit.toString() }
    });
  }

  // ============================================
  // Category Endpoints
  // ============================================
  
  getCategories(): Observable<Category[]> {
    return this.http.get<Category[]>(`${this.apiUrl}/categories`);
  }

  getCategory(slug: string): Observable<Category> {
    return this.http.get<Category>(`${this.apiUrl}/categories/${slug}`);
  }
}
