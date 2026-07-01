import { Component, inject } from '@angular/core';
import { PullRequest } from '../../../core/review-portal-api/models/pull-request.model';
import { PullRequestsTableComponent } from '../pull-requests-table/pull-requests-table.component';
import { ReviewPortalApiService } from '../../../core/review-portal-api/review-portal-api.service';
import { SpinnerService } from '../../../shared/spinner.service';

@Component({
  selector: 'app-all-pull-requests',
  imports: [PullRequestsTableComponent],
  templateUrl: './all-pull-requests.component.html',
  styleUrl: './all-pull-requests.component.css'
})
export class AllPullRequestsComponent {
  allPullRequests: PullRequest[] = [];

  readonly reviewPortalApi = inject(ReviewPortalApiService);
  readonly spinner = inject(SpinnerService);

  ngOnInit(): void {
    this.spinner.show();
    this.reviewPortalApi.allPullRequests().subscribe({
      next: (pullRequests) => {
        this.allPullRequests = pullRequests;
        this.spinner.hide();
      },
      error: (error) => {
        console.error(error);
        this.spinner.hide();
      },
    });
  }
}
