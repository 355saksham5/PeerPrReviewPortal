using ReviewPortalApi.Models;
using ReviewPortalApi.Models.Groups;
using ReviewPortalApi.Models.Users;
using ReviewPortalApi.Repository;
using ReviewPortalApi.Utils;

namespace ReviewPortalApi.Business;

public class UsersBal : IUsersBal
{
    private readonly IUsersRepository _usersRepository;
    private readonly IPullRequestRepository _pullRequestRepository;
    private readonly IRepositoriesRepository _repositoriesRepository;

    public UsersBal(IUsersRepository usersRepository, IPullRequestRepository pullRequestRepository,
        IRepositoriesRepository repositoriesRepository)
    {
        _usersRepository = usersRepository;
        _pullRequestRepository = pullRequestRepository;
        _repositoriesRepository = repositoriesRepository;
    }

    public async Task<List<UserViewModel>> GetAllUsersAsync()
    {
        var users = await _usersRepository.GetAllUsersAsync();
        return users.Select(user => new UserViewModel
        {
            Id = user.Id,
            Username = user.Username,
            Status = user.Status.ToString(),
            UserRole = user.UserRole.ToString(),
            GroupInfo = user.Groups.Select(group => new GroupInfo
            {
                Id = group.Id,
                Name = group.Name
            }).ToList()
        }).ToList();
    }

    public async Task<UserViewModel> GetUserAsync(int userId)
    {
        var user = await _usersRepository.GetUserAsync(userId);

        if (user is null)
        {
            throw new KeyNotFoundException("User does not exist.");
        }

        return new UserViewModel
        {
            Id = user.Id,
            Username = user.Username,
            Status = user.Status.ToString(),
            UserRole = user.UserRole.ToString(),
            TotalReviews = user.TotalReviews
        };
    }

    public async Task<List<PullRequestViewModel>> GetAssignedPullRequestsAsync(int id)
    {
        var pullRequests = await _pullRequestRepository.GetAssignedPullRequestsAsync(id);
        var repoPriorities = new Dictionary<string, int>();

        foreach (var repositoryName in pullRequests.Select(pr => pr.Repository).Distinct())
        {
            repoPriorities[repositoryName] = await _repositoriesRepository.GetRepositoryPriorityAsync(repositoryName);
        }

        return pullRequests
            .OrderBy(pr => repoPriorities.GetValueOrDefault(pr.Repository, int.MaxValue))
            .Select(pr => new PullRequestViewModel
            {
                Id = pr.Id,
                Title = pr.Url,
                Url = pr.Url,
                Author = new ReviewerInfo
                {
                    Id = pr.Author.Id,
                    Username = pr.Author.Username
                },
                AddedDate = pr.AddedDate,
                Repository = pr.Repository,
                Reviewers = pr.Reviewers.Select(r => new ReviewerInfo
                {
                    Id = r.Reviewer.Id,
                    Username = r.Reviewer.Username
                }).ToList(),
                Status = Helpers.CalculateReviewStatus(pr.Reviewers).ToString()
            }).ToList();
    }

    public async Task<List<PullRequestViewModel>> GetMyPullRequestsAsync(int id)
    {
        var pullRequests = await _pullRequestRepository.GetMyPullRequestsAsync(id);

        return pullRequests.Select(pr => new PullRequestViewModel
        {
            Id = pr.Id,
            Title = pr.Url,
            Url = pr.Url,
            Author = new ReviewerInfo
            {
                Id = pr.Author.Id,
                Username = pr.Author.Username
            },
            AddedDate = pr.AddedDate,
            Repository = pr.Repository,
            Reviewers = pr.Reviewers.Select(r => new ReviewerInfo
                {
                    Id = r.Reviewer.Id,
                    Username = r.Reviewer.Username
                })
                .ToList(),
            Status = Helpers.CalculateReviewStatus(pr.Reviewers).ToString()
        }).ToList();
    }

    public async Task UpdateUserAsync(UserSettings userSettings, int userId)
    {
        var user = await _usersRepository.GetUserAsync(userId);

        if (user is null)
        {
            throw new KeyNotFoundException("User not found");
        }

        user.UserRole = userSettings.UserRole;
        user.Status = userSettings.Status;

        await _usersRepository.UpdateUserAsync(user);
    }

    public async Task<List<UserViewModel>> GetLeaderboardAsync()
    {
        var users = await _usersRepository.GetAllUsersAsync();

        return users
            .OrderByDescending(user => user.TotalReviews)
            .ThenBy(user => user.Username)
            .Select(user => new UserViewModel
            {
                Id = user.Id,
                Username = user.Username,
                Status = user.Status.ToString(),
                UserRole = user.UserRole.ToString(),
                TotalReviews = user.TotalReviews
            })
            .ToList();
    }

    public async Task UpdateCurrentUserStatusAsync(ReviewerStatusEnum status, int userId)
    {
        var user = await _usersRepository.GetUserAsync(userId);

        if (user is null)
        {
            throw new KeyNotFoundException("User not found");
        }

        user.Status = status;
        await _usersRepository.UpdateUserAsync(user);
    }
}
