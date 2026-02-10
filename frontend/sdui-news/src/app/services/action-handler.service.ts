import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { UIAction } from '../models/interfaces';

@Injectable({
  providedIn: 'root'
})
export class ActionHandlerService {
  constructor(private router: Router) {}

  /**
   * Handle UI actions from SDUI components
   */
  handleAction(action: UIAction | any): void {
    if (!action || !action.type) return;

    switch (action.type) {
      case 'navigate':
        this.handleNavigate(action);
        break;
      case 'external':
        this.handleExternal(action);
        break;
      case 'api':
        this.handleApiCall(action);
        break;
      case 'dismiss':
        // Handle dismissible components (like banners)
        break;
      default:
        console.warn('Unknown action type:', action.type);
    }
  }

  private handleNavigate(action: UIAction): void {
    if (action.route) {
      if (action.params) {
        this.router.navigate([action.route], { queryParams: action.params });
      } else {
        this.router.navigate([action.route]);
      }
    }
  }

  private handleExternal(action: UIAction): void {
    if (action.url) {
      window.open(action.url, '_blank');
    }
  }

  private handleApiCall(action: UIAction): void {
    // Implement API call actions if needed
    console.log('API action:', action);
  }
}
