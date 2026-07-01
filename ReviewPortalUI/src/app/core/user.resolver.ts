import { ResolveFn } from '@angular/router';
import { ReviewPortalApiService } from './review-portal-api/review-portal-api.service';
import { inject } from '@angular/core';
import { User } from './review-portal-api/models/user.model';

export const userResolver: ResolveFn<User> = (route, state) => {
  const reviewPortalApi = inject(ReviewPortalApiService);

  return reviewPortalApi.getUser();
};
