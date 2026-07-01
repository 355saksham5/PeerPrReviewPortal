import { Component, inject } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import {
  MatDialogActions,
  MatDialogContent,
  MatDialogRef,
  MatDialogTitle,
} from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { FormsModule } from '@angular/forms';
import { MatInputModule } from '@angular/material/input';
import { SpinnerService } from '../../shared/spinner.service';
import { ReviewPortalApiService } from '../../core/review-portal-api/review-portal-api.service';
import { isValidGithubPullRequestUrl } from '../../shared/url.utils';

@Component({
  selector: 'app-add-pull-request-dialog',
  imports: [
    MatButtonModule,
    MatDialogActions,
    MatDialogContent,
    MatDialogTitle,
    MatFormFieldModule,
    FormsModule,
    MatInputModule,
  ],
  templateUrl: './add-pull-request-dialog.component.html',
  styleUrl: './add-pull-request-dialog.component.css',
})
export class AddPullRequestDialogComponent {
  url: string = '';
  validationError: string | null = null;
  dialogRef = inject(MatDialogRef<AddPullRequestDialogComponent>);
  spinner = inject(SpinnerService);
  reviewPortalApi = inject(ReviewPortalApiService);

  onSubmit(): void {
    this.validationError = null;

    if (!isValidGithubPullRequestUrl(this.url)) {
      this.validationError = 'Enter a valid GitHub pull request URL (https://github.com/.../pull/...).';
      return;
    }

    this.spinner.show();
    this.reviewPortalApi.addPullRequest(this.url).subscribe({
      next: () => {
        this.spinner.hide();
        this.dialogRef.close(true);
      },
      error: () => {
        this.spinner.hide();
        this.validationError = 'Could not add the pull request. Please try again.';
      },
    });
  }

  onCancel(): void {
    this.dialogRef.close();
  }
}
