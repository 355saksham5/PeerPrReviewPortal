using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using ReviewPortalApi.Business;
using ReviewPortalApi.Extension;
using ReviewPortalApi.Models;
using ReviewPortalApi.Repository;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRouting(options =>
{
    options.LowercaseUrls = true;
    options.LowercaseQueryStrings = true;
});

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGenWithJwtBearerSecurity();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policyBuilder =>
    {
        policyBuilder.WithOrigins("https://localhost:4200", "http://localhost:4200");
        policyBuilder.WithMethods("GET", "POST", "PUT", "DELETE");
        policyBuilder.AllowAnyHeader();
    });
});

builder.AddJwtAuthentication();

builder.Services.AddScoped<IPullRequestBal, PullRequestBal>();
builder.Services.AddScoped<IUsersBal, UsersBal>();
builder.Services.AddScoped<IGroupBal, GroupBal>();
builder.Services.AddScoped<IAuthBal, AuthBal>();
builder.Services.AddScoped<IRepositoriesBal, RepositoriesBal>();

builder.Services.AddScoped<IPullRequestRepository, PullRequestRepository>();
builder.Services.AddScoped<IUsersRepository, UsersRepository>();
builder.Services.AddScoped<IGroupRepository, GroupRepository>();
builder.Services.AddScoped<IRepositoriesRepository, RepositoriesRepository>();

builder.AddMongoDbContext();

builder.Services.AddDbContextPool<ApiDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var githubClientSection = builder.Configuration.GetSection(GithubClientSettings.GithubAppClientSettings);
builder.Services.Configure<GithubClientSettings>(githubClientSection);

var githubAppClientSettings = githubClientSection.Get<GithubClientSettings>();
var githubApiClientSettings = builder.Configuration.GetSection(GithubClientSettings.GithubApiClientSettings)
    .Get<GithubClientSettings>();

builder.Services.AddRefitClientWithSettings<IGithubClient>(githubAppClientSettings, JsonNamingPolicy.SnakeCaseLower);
builder.Services.AddRefitClientWithSettings<IGithubApiClient>(githubApiClientSettings, JsonNamingPolicy.SnakeCaseLower)
    .ConfigureHttpClient(client =>
        client.DefaultRequestHeaders.Add("Accept", "application/vnd.github+json"));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
