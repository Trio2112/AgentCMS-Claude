using AgentCmsClaude.Api.Data;
using Microsoft.OpenApi.Models;
using AgentCmsClaude.Api.Mappings;
using AgentCmsClaude.Api.Middleware;
using AgentCmsClaude.Api.Repositories;
using AgentCmsClaude.Api.Repositories.Interfaces;
using AgentCmsClaude.Api.Services;
using AgentCmsClaude.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

// Asset storage options
builder.Services.Configure<AssetStorageOptions>(builder.Configuration.GetSection("Assets"));

// Repositories
builder.Services.AddScoped<ISiteRepository, SiteRepository>();
builder.Services.AddScoped<IPageRepository, PageRepository>();
builder.Services.AddScoped<IAssetRepository, AssetRepository>();

// Services
builder.Services.AddScoped<ISiteService, SiteService>();
builder.Services.AddScoped<IPageService, PageService>();
builder.Services.AddScoped<IAssetService, AssetService>();

// AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("ApiKey", new OpenApiSecurityScheme
    {
        Name = "X-API-Key",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Description = "API key required for write operations (POST, PUT, DELETE)"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "ApiKey"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Swagger UI
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

// API key middleware (enforces auth on write verbs)
app.UseMiddleware<ApiKeyMiddleware>();

app.MapControllers();

app.Run();
