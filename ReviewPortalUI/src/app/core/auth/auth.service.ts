import { inject, Injectable, signal } from '@angular/core';
import { authConfig } from './auth.config';
import { Router } from '@angular/router';
import { DOCUMENT } from '@angular/common';
import { ReviewPortalApiService } from '../review-portal-api/review-portal-api.service';

const OAUTH_STATE_KEY = 'oauth_state';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private readonly router = inject(Router);
  private readonly document = inject(DOCUMENT);
  private readonly reviewPortalApi = inject(ReviewPortalApiService);

  public isAuthenticated = signal(this.getToken() !== null);

  authorize(): void {
    const state = crypto.randomUUID();
    sessionStorage.setItem(OAUTH_STATE_KEY, state);

    const params = new URLSearchParams({
      client_id: authConfig.clientId,
      redirect_uri: authConfig.callBackUrl,
      state,
    });

    this.document.location.replace(`${authConfig.authorizeUrl}?${params.toString()}`);
  }

  handleCallback(): void {
    const url = new URL(this.document.location.href);
    const code = url.searchParams.get('code');
    const state = url.searchParams.get('state');
    const savedState = sessionStorage.getItem(OAUTH_STATE_KEY);
    sessionStorage.removeItem(OAUTH_STATE_KEY);

    if (!code || !state || !savedState || state !== savedState) {
      this.logout();
      this.router.navigate(['/callback'], { queryParams: { error: 'invalid_oauth_state' } });
      return;
    }

    this.reviewPortalApi.login(code).subscribe({
      next: (response) => {
        localStorage.setItem('access_token', response.token);
        this.isAuthenticated.set(true);
        this.router.navigate(['/']);
      },
      error: () => {
        this.logout();
        this.router.navigate(['/callback'], { queryParams: { error: 'login_failed' } });
      },
    });
  }

  hasValidToken(): boolean {
    return this.getToken() !== null;
  }

  getToken(): string | null {
    const token = localStorage.getItem('access_token');

    if (token && this.isTokenExpired(token)) {
      this.logout();
      return null;
    }

    return token;
  }

  logout(): void {
    localStorage.removeItem('access_token');
    this.isAuthenticated.set(false);
  }

  isTokenExpired(token: string): boolean {
    try {
      const payload = JSON.parse(atob(token.split('.')[1]));
      const expiration = new Date(payload.exp * 1000);
      return expiration < new Date();
    } catch {
      return true;
    }
  }
}
