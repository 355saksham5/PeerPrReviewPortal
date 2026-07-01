using ReviewPortalApi.Models;
using ReviewPortalApi.Models.Users;
using ReviewPortalApi.Repository;
using ReviewPortalApi.Utils;

namespace ReviewPortalApi.Business;

public class PullRequestBal : IPullRequestBal
{
    private readonly IPullRequestRepository _pullRequestRepository;
    private readonly IGroupRepository _groupRepository;
    private readonly IUsersRepository _usersRepository;
    private const string BusinessRuleApi = "businessruleapi";

    public PullRequestBal(IPullRequestRepository pullRequestRepository, IGroupRepository groupRepository, IUsersRepository usersRepository)
    {
        _pullRequestRepository = pullRequestRepository;
        _groupRepository = groupRepository;
        _usersRepository = usersRepository;
    }

    public async Task<PullRequestViewModel> AddAsync(NewPullRequest pullRequest, string authorName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(authorName);

        var repository = GetRepoName(pullRequest.Url);
        var groups = await _groupRepository.GetGroupsByRepositoryAsync(repository);
        if (groups is not { Count: > 0 })
        {
            groups = await _groupRepository.GetGroupsByRepositoryAsync("default");
        }

        if (repository == BusinessRuleApi && groups.Count > 0)
        {
            groups.Add(groups[^1]);
        }

        HashSet<string> restrictedReviewers = [authorName];
        var reviewers = groups.Select(group => GetOptimalReviewer(group, restrictedReviewers)).ToList();
        var author = await _usersRepository.GetUserByUserNameAsync(authorName);
        if (author is null)
        {
            throw new KeyNotFoundException("User not found");
        }

        var currentTime = DateTime.UtcNow;
        var newPullRequest = new PullRequest
        {
            Url = pullRequest.Url,
            AddedDate = currentTime,
            Repository = repository,
            AuthorId = author.Id
        };

        await _pullRequestRepository.AddPullRequestAsync(newPullRequest, reviewers);

        reviewers.ForEach(reviewer =>
            {
                reviewer.TotalReviews += 1;
                reviewer.LastAssigned = currentTime;
            }
        );

        await _usersRepository.UpdateUsersAsync(reviewers);

        return new PullRequestViewModel
        {
            Id = newPullRequest.Id,
            Title = newPullRequest.Url,
            Url = newPullRequest.Url,
            Author = new ReviewerInfo
            {
                Id = author.Id,
                Username = author.Username
            },
            AddedDate = newPullRequest.AddedDate,
            Repository = newPullRequest.Repository,
            Reviewers = newPullRequest.Reviewers.Select(r => new ReviewerInfo 
                {
                    Id = r.Reviewer.Id,
                    Username = r.Reviewer.Username
                })
                .ToList(),
            Status = ReviewStatusEnum.Open.ToString()
        };
    }

    public async Task<List<PullRequestViewModel>> GetAllAsync()
    {
        var pullRequests = await _pullRequestRepository.GetAllPullRequestsAsync();

        return pullRequests.Select(pr => new PullRequestViewModel
        {
            Id = pr.Id,
            Title = pr.Url,
            Url = pr.Url,
            Author = new ReviewerInfo
            {
                Id = pr.Author.Id,
                Username = pr.Author.Username,
            },
            AddedDate = pr.AddedDate,
            Repository = pr.Repository,
            Reviewers = pr.Reviewers.Select(r => new ReviewerInfo()
            {
                Id = r.Reviewer.Id,
                Username = r.Reviewer.Username,
            }).ToList(),
            Status = Helpers.CalculateReviewStatus(pr.Reviewers).ToString(),
        }).ToList();
    }

    public async Task UpdateStatusAsync(int pullRequestId, int userId, ReviewStatusEnum newStatus)
    {
        var pullRequest = await _pullRequestRepository.GetPullRequestByIdAsync(pullRequestId);

        if (pullRequest is null)
        {
            throw new KeyNotFoundException("Pull request not found");
        }

        var pullRequestReviewer = pullRequest.Reviewers
            .FirstOrDefault(r => r.ReviewerId == userId);

        if (pullRequestReviewer is null)
        {
            throw new KeyNotFoundException("Reviewer not found");
        }

        pullRequestReviewer.ReviewStatus = newStatus;

        if (newStatus == ReviewStatusEnum.RequestChanges)
        {
            foreach (var reviewer in pullRequest.Reviewers)
            {
                reviewer.ReviewStatus = ReviewStatusEnum.RequestChanges;
            }
        }

        await _pullRequestRepository.UpdatePullRequestAsync(pullRequest);
    }

    public async Task UpdateReviewersAsync(int pullRequestId, List<int> reviewersId)
    {
        var pullRequest = await _pullRequestRepository.GetPullRequestByIdAsync(pullRequestId);

        if (pullRequest is null)
        {
            throw new KeyNotFoundException("Pull request not found.");
        }

        foreach (var reviewer in pullRequest.Reviewers.Select(r => r.Reviewer))
        {
            reviewer.TotalReviews--;
        }

        var newReviewers = await _usersRepository.GetUsersByUserIdAsync(reviewersId);

        if (newReviewers.Count != reviewersId.Count)
        {
            throw new InvalidOperationException("One or more reviewer IDs are invalid.");
        }

        foreach (var reviewer in newReviewers)
        {
            reviewer.TotalReviews++;
        }

        var updatedReviewers = newReviewers.Select(user => new PullRequestReviewer
        {
            PullRequestId = pullRequestId,
            ReviewerId = user.Id,
            PullRequest = pullRequest,
            Reviewer = user
        }).ToList();

        pullRequest.Reviewers = updatedReviewers;

        await _pullRequestRepository.UpdatePullRequestAsync(pullRequest);
    }

    #region Private functions

    private static string GetRepoName(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            throw new ArgumentException("URL cannot be null or empty.");
        }

        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
        {
            throw new ArgumentException("Invalid URL format.");
        }

        if (!uri.Host.Equals("github.com", StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("URL must be a GitHub URL.");
        }

        var segments = uri.AbsolutePath.Trim('/').Split('/', StringSplitOptions.RemoveEmptyEntries);
        if (segments.Length < 2)
        {
            throw new ArgumentException("Invalid GitHub URL format.");
        }

        return segments[1].ToLowerInvariant();
    }

    private static User GetOptimalReviewer(Group group, HashSet<string> restrictedReviewers)
    {
        var reviewer = group.Users
            .Where(user => user.Status == ReviewerStatusEnum.Active &&
                           !restrictedReviewers.Contains(user.Username))
            .OrderBy(user => user.TotalReviews)
            .ThenBy(user => user.LastAssigned)
            .FirstOrDefault();

        if (reviewer is null)
        {
            throw new KeyNotFoundException("No reviewers found");
        }
        restrictedReviewers.Add(reviewer.Username);
        return reviewer;
    }

    #endregion
}