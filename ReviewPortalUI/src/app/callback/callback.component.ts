import { Component, inject, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { AuthService } from '../core/auth/auth.service';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatButtonModule } from '@angular/material/button';

@Component({
  selector: 'app-callback',
  imports: [MatProgressSpinnerModule, MatButtonModule],
  templateUrl: './callback.component.html',
  styleUrl: './callback.component.css'
})
export class CallbackComponent implements OnInit {
  private readonly authService = inject(AuthService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  errorMessage: string | null = null;

  ngOnInit(): void {
    const error = this.route.snapshot.queryParamMap.get('error');
    if (error) {
      this.errorMessage = error === 'invalid_oauth_state'
        ? 'Sign-in could not be verified. Please try again.'
        : 'Sign-in failed. Please try again.';
      return;
    }

    this.authService.handleCallback();
  }

  retryLogin(): void {
    this.authService.authorize();
  }

  goHome(): void {
    this.router.navigate(['/']);
  }
}
