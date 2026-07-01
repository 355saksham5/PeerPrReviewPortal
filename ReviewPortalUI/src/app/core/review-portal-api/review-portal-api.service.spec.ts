import { TestBed } from '@angular/core/testing';

import { ReviewPortalApiService } from './review-portal-api.service';

describe('ReviewPortalApiService', () => {
  let service: ReviewPortalApiService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ReviewPortalApiService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
