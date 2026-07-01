import { Component, inject } from '@angular/core';
import { PullRequestsTableComponent } from "../pull-requests-table/pull-requests-table.component";
import { PullRequest } from '../../../core/review-portal-api/models/pull-request.model';
import { ReviewPortalApiService } from '../../../core/review-portal-api/review-portal-api.service';
import { SpinnerService } from '../../../shared/spinner.service';
import { MatSnackBar } from '@angular/material/snack-bar';

@Component({
  selector: 'app-assigned-pull-requests',
  imports: [PullRequestsTableComponent],
  templateUrl: './assigned-pull-requests.component.html',
  styleUrl: './assigned-pull-requests.component.css'
})
export class AssignedPullRequestsComponent {
  assignedPullRequests: PullRequest[] = [];

  readonly reviewPortalApi = inject(ReviewPortalApiService);
  readonly spinner = inject(SpinnerService);

  ngOnInit(): void {
    this.spinner.show();
    this.reviewPortalApi.assignedPullRequests().subscribe({
      next: (pullRequests) => {
        this.assignedPullRequests = pullRequests;
        this.spinner.hide();
      },
      error: (error) => {
        console.error(error);
        this.spinner.hide();
      },
    });
  }
}
