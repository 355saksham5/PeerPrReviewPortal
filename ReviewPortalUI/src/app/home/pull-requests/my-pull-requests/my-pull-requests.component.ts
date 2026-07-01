import { Component, inject } from '@angular/core';
import { PullRequestsTableComponent } from "../pull-requests-table/pull-requests-table.component";
import { PullRequest } from '../../../core/review-portal-api/models/pull-request.model';
import { SpinnerService } from '../../../shared/spinner.service';
import { ReviewPortalApiService } from '../../../core/review-portal-api/review-portal-api.service';

@Component({
  selector: 'app-my-pull-requests',
  imports: [PullRequestsTableComponent],
  templateUrl: './my-pull-requests.component.html',
  styleUrl: './my-pull-requests.component.css'
})
export class MyPullRequestsComponent {
  myPullRequests: PullRequest[] = [];

  readonly reviewPortalApi = inject(ReviewPortalApiService);
  readonly spinner = inject(SpinnerService);

  ngOnInit(): void {
    this.spinner.show();
    this.reviewPortalApi.myPullRequests().subscribe({
      next: (pullRequests) => {
        this.myPullRequests = pullRequests;
        this.spinner.hide();
      },
      error: (error) => {
        console.error(error);
        this.spinner.hide();
      },
    });
  }
}
