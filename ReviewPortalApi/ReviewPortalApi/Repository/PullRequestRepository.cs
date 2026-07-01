using Microsoft.EntityFrameworkCore;
using ReviewPortalApi.Models;
using ReviewPortalApi.Models.Users;

namespace ReviewPortalApi.Repository;

public class PullRequestRepository : IPullRequestRepository
{
    private readonly ApiDbContext _context;

    public PullRequestRepository(ApiDbContext context)
    {
        _context = context;
    }

    public async Task<List<PullRequest>> GetAllPullRequestsAsync()
    {
        return await _context.PullRequests
            .Include(pr => pr.Author)
            .Include(pr => pr.Reviewers)
            .ThenInclude(r => r.Reviewer)
            .ToListAsync();
    }

    public async Task AddPullRequestAsync(PullRequest pullRequest, List<User> reviewers)
    {
        foreach(var reviewer in reviewers)
        {
            pullRequest.Reviewers.Add(new PullRequestReviewer
            {
                ReviewerId = reviewer.Id
            });
        }

        await _context.PullRequests.AddAsync(pullRequest);
        await _context.SaveChangesAsync();
    }

    public async Task<List<PullRequest>> GetMyPullRequestsAsync(int authorId)
    {
        return await _context.PullRequests
            .Where(pr => pr.AuthorId == authorId)
            .Include(pr => pr.Author) 
            .Include(pr => pr.Reviewers) 
            .ThenInclude(reviewer => reviewer.Reviewer)
            .ToListAsync();
    }

    public async Task UpdatePullRequestAsync(PullRequest pullRequest)
    {
        _context.PullRequests.Update(pullRequest);
        await _context.SaveChangesAsync();
    }

    public async Task<List<PullRequest>> GetAssignedPullRequestsAsync(int id)
    {
        return await _context.PullRequests
            .Where(pr => pr.Reviewers.Any(r => r.ReviewerId == id && r.ReviewStatus != ReviewStatusEnum.Approved))
            .Include(pr => pr.Author) 
            .Include(pr => pr.Reviewers)
            .ThenInclude(reviewer => reviewer.Reviewer)
            .ToListAsync();
    }

    public async Task<PullRequest?> GetPullRequestByIdAsync(int id)
    {
        return await _context.PullRequests
            .Include(pr => pr.Reviewers)
            .ThenInclude(r => r.Reviewer)
            .FirstOrDefaultAsync(pr => pr.Id == id);
    }
}
