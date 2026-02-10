import { Injectable, Type } from '@angular/core';
import { HeroArticleComponent } from '../components/sdui/hero-article/hero-article.component';
import { ArticleListComponent } from '../components/sdui/article-list/article-list.component';
import { CategoryTabsComponent } from '../components/sdui/category-tabs/category-tabs.component';
import { CarouselComponent } from '../components/sdui/carousel/carousel.component';
import { BannerComponent } from '../components/sdui/banner/banner.component';
import { SectionHeaderComponent } from '../components/sdui/section-header/section-header.component';
import { BreakingNewsComponent } from '../components/sdui/breaking-news/breaking-news.component';
import { SpacerComponent } from '../components/sdui/spacer/spacer.component';
import { NewsletterComponent } from '../components/sdui/newsletter/newsletter.component';
import { ArticleCardComponent } from '../components/sdui/article-card/article-card.component';

export interface ComponentRegistry {
  [key: string]: Type<any>;
}

@Injectable({
  providedIn: 'root'
})
export class ComponentRegistryService {
  /**
   * Registry mapping component type names to Angular components
   * This is the core of SDUI - mapping server component types to client components
   */
  private registry: ComponentRegistry = {
    'HeroArticle': HeroArticleComponent,
    'ArticleList': ArticleListComponent,
    'ArticleCard': ArticleCardComponent,
    'CategoryTabs': CategoryTabsComponent,
    'Carousel': CarouselComponent,
    'Banner': BannerComponent,
    'SectionHeader': SectionHeaderComponent,
    'BreakingNews': BreakingNewsComponent,
    'Spacer': SpacerComponent,
    'Newsletter': NewsletterComponent
  };

  /**
   * Get a component class by its type name
   */
  getComponent(type: string): Type<any> | null {
    return this.registry[type] || null;
  }

  /**
   * Register a new component type
   */
  registerComponent(type: string, component: Type<any>): void {
    this.registry[type] = component;
  }

  /**
   * Check if a component type is registered
   */
  hasComponent(type: string): boolean {
    return type in this.registry;
  }

  /**
   * Get all registered component types
   */
  getRegisteredTypes(): string[] {
    return Object.keys(this.registry);
  }
}
