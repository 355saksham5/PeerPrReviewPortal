using Microsoft.EntityFrameworkCore;
using MongoDB.EntityFrameworkCore.Extensions;
using ReviewPortalApi.Models.MongoDbModels;

namespace ReviewPortalApi.Repository;

public class MongoDbContext : DbContext
{
    public DbSet<UserMg> Users { get; set; }
    public DbSet<PullReqMg> PullRequests { get; set; }
    public DbSet<GroupMg> Groups { get; set; }
    public DbSet<RepoMg> Repositories { get; set; }

    public MongoDbContext(DbContextOptions<MongoDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<UserMg>().ToCollection("users");
        modelBuilder.Entity<RepoMg>().ToCollection("repos");
        modelBuilder.Entity<PullReqMg>().ToCollection("pullrequests");
        modelBuilder.Entity<GroupMg>().ToCollection("groups");
    }
}
