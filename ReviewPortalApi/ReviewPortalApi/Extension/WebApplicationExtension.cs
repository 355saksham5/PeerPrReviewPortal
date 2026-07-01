using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MongoDB.Driver;
using Refit;
using ReviewPortalApi.Models;
using ReviewPortalApi.Repository;

namespace ReviewPortalApi.Extension;

public static class WebApplicationExtension
{
    public static void AddJwtAuthentication(this WebApplicationBuilder builder)
    {
        var jwtConfigSection = builder.Configuration.GetSection(JwtOption.SectionName);
        builder.Services.Configure<JwtOption>(jwtConfigSection);

        var jwtConfig = jwtConfigSection.Get<JwtOption>();
        ArgumentNullException.ThrowIfNull(jwtConfig, "Jwt configuration is missing or invalid.");

        if (string.IsNullOrWhiteSpace(jwtConfig.Secret) || jwtConfig.Secret.Length < 32)
        {
            throw new InvalidOperationException(
                "Jwt:Secret must be at least 32 characters. Configure it via User Secrets or environment variables.");
        }

        if (string.IsNullOrWhiteSpace(jwtConfig.Issuer) || string.IsNullOrWhiteSpace(jwtConfig.Audience))
        {
            throw new InvalidOperationException("Jwt:Issuer and Jwt:Audience must be configured.");
        }

        builder.Services.AddAuthorization();
        builder.Services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultForbidScheme = JwtBearerDefaults.AuthenticationScheme;
        }).AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                IssuerSigningKey =
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtConfig.Secret)),
                ValidIssuer = jwtConfig.Issuer,
                ValidAudience = jwtConfig.Audience,
                RoleClaimType = ClaimTypes.Role,
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateIssuerSigningKey = true,
                ValidateLifetime = true
            };
        });
    }

    public static IHttpClientBuilder AddRefitClientWithSettings<TClient>(this IServiceCollection services,
        HttpClientSettings? httpClientSettings, JsonNamingPolicy namingPolicy) where TClient : class
    {
        ArgumentNullException.ThrowIfNull(httpClientSettings, $"{nameof(httpClientSettings)} is missing or invalid");

        return services.AddRefitClient<TClient>(GetDefaultRefitSettings(namingPolicy))
            .ConfigureHttpClient(httpClient =>
            {
                httpClient.BaseAddress = new Uri(httpClientSettings.BaseUrl);
                httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
                httpClient.DefaultRequestHeaders.Add("User-Agent", "ReviewPortal/0.0.1 (Web)");

                if (int.TryParse(httpClientSettings.Timeout, out var timeoutMs) && timeoutMs > 0)
                {
                    httpClient.Timeout = TimeSpan.FromMilliseconds(timeoutMs);
                }
            });
    }

    private static RefitSettings GetDefaultRefitSettings(JsonNamingPolicy policy)
    {
        return new RefitSettings
        {
            ContentSerializer = new SystemTextJsonContentSerializer(new JsonSerializerOptions
            {
                PropertyNamingPolicy = policy,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                UnmappedMemberHandling = JsonUnmappedMemberHandling.Skip,
                PropertyNameCaseInsensitive = true
            })
        };
    }

    public static void AddSwaggerGenWithJwtBearerSecurity(this IServiceCollection services)
    {
        services.AddSwaggerGen(option =>
        {
            option.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Description = "JWT Authorization header using the Bearer scheme",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer"
            });

            option.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });
        });
    }

    public static void AddMongoDbContext(this WebApplicationBuilder builder)
    {
        var mongoSection = builder.Configuration.GetSection(MongoDbSettings.SectionName);
        builder.Services.Configure<MongoDbSettings>(mongoSection);

        var mongoSettings = mongoSection.Get<MongoDbSettings>()
            ?? throw new InvalidOperationException("MongoDb configuration is missing or invalid.");

        var mongoClient = new MongoClient(mongoSettings.ConnectionString);
        builder.Services.AddSingleton<IMongoClient>(mongoClient);
        builder.Services.AddDbContextPool<MongoDbContext>(options =>
            options.UseMongoDB(mongoClient, mongoSettings.DatabaseName));
    }
}
