using ReviewPortalApi.Models;

namespace ReviewPortalApi.Utils;

public static class Helpers
{
    public static ReviewStatusEnum CalculateReviewStatus(List<PullRequestReviewer> pullRequestReviewers)
    {
        if (pullRequestReviewers.Any(r => r.ReviewStatus == ReviewStatusEnum.RequestChanges))
        {
            return ReviewStatusEnum.RequestChanges;
        }

        if (pullRequestReviewers.Any(r => r.ReviewStatus == ReviewStatusEnum.InReview))
        {
            return ReviewStatusEnum.InReview;
        }

        return pullRequestReviewers.All(r => r.ReviewStatus == ReviewStatusEnum.Approved) ? ReviewStatusEnum.Approved : ReviewStatusEnum.Open;
    }
}