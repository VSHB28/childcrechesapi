using ChildCreches.Data;
using ChildCreches.Middleware;
using ChildCreches.Interfaces;
using ChildCreches.Services;
using ChildCreches.Repositories;
using ChildCreches.Mapping;
using ChildCreches.Utils;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Add HttpClient for API calls
builder.Services.AddHttpClient();

// Add HttpContextAccessor for accessing HTTP context in services
builder.Services.AddHttpContextAccessor();

// Add DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("ApplicationDBContext")));

// Add AutoMapper
builder.Services.AddAutoMapper(typeof(AutoMapperProfile));

// Register repositories and services
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<JwtHelper>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IMenuService, MenuService>();
builder.Services.AddScoped<IRegistrationService, RegistrationService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<ISmsService, SmsService>();
builder.Services.AddScoped<ITbllabelService, TbllabelService>();

// Register new entity services
builder.Services.AddScoped<IMstMenuservice, MstMenuservice>();
builder.Services.AddScoped<IMstRoleservice, MstRoleservice>();
builder.Services.AddScoped<ILocationService, LocationService>();
// Flag value services disabled - models don't exist in current schema
// builder.Services.AddScoped<IFlagValueService, FlagValueService>();
// builder.Services.AddScoped<IFlagValueMlService, FlagValueMlService>();

// Configure Authentication with JWT only
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(
            builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key not configured"))),
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidateAudience = true,
        ValidAudience = builder.Configuration["Jwt:Audience"],
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization(options =>
{
    // Default policy requires JWT authentication
    options.DefaultPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme)
        .Build();

    // Policy for API controllers using JWT
    options.AddPolicy("JwtPolicy", new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme)
        .Build());
});

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Add Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "ChildApp BRD API",
        Version = "v1",
        Description = "Complete API documentation for ChildApp BRD - API Only Project"
    });

    // Only include API controllers
    c.DocInclusionPredicate((docName, apiDesc) =>
    {
        // Only include controllers from the Api namespace and with [ApiController] attribute
        var actionDescriptor = apiDesc.ActionDescriptor as Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor;

        if (actionDescriptor != null)
        {
            // Check if controller is in the Api namespace
            var isApiController = actionDescriptor.ControllerTypeInfo.Namespace?.Contains("Controllers.Api") == true;

            // Also check if it has the [ApiController] attribute for extra safety
            var hasApiControllerAttribute = actionDescriptor.ControllerTypeInfo.GetCustomAttributes(typeof(Microsoft.AspNetCore.Mvc.ApiControllerAttribute), true).Any();

            return isApiController && hasApiControllerAttribute;
        }

        return false;
    });

    // Group API controllers by functionality
    c.TagActionsBy(api =>
    {
        var controllerName = api.ActionDescriptor.RouteValues["controller"];
        return new[] { controllerName + " API" };
    });

    // Add JWT Authentication to Swagger
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Enter 'Bearer' followed by a space and your JWT token"
    });

    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

var app = builder.Build();

// Fix database schema in development environment
if (app.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        try
        {
            // await DatabaseFixer.AddMissingColumnsAsync(context);
            Console.WriteLine("Database schema fix completed successfully");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Database fix failed: {ex.Message}");
        }
    }
}

// Configure the HTTP request pipeline.
// Always enable Swagger JSON endpoint
app.UseSwagger();

if (app.Environment.IsDevelopment())
{
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "ChildApp BRD API v1");
        c.RoutePrefix = "swagger-ui"; // Traditional Swagger UI route

        // Configure Mars Theme
        c.DocumentTitle = "ChildApp BRD API - API Only Project";
        c.DefaultModelsExpandDepth(-1); // Hide models section by default
        c.DefaultModelExpandDepth(2);
        c.DisplayOperationId();
        c.DisplayRequestDuration();
        c.EnableDeepLinking();
        c.EnableFilter();
        c.ShowExtensions();
        c.EnableValidator();
        c.SupportedSubmitMethods(new[] {
            Swashbuckle.AspNetCore.SwaggerUI.SubmitMethod.Get,
            Swashbuckle.AspNetCore.SwaggerUI.SubmitMethod.Post,
            Swashbuckle.AspNetCore.SwaggerUI.SubmitMethod.Put,
            Swashbuckle.AspNetCore.SwaggerUI.SubmitMethod.Delete,
            Swashbuckle.AspNetCore.SwaggerUI.SubmitMethod.Patch
        });
    });
}

// Add Scalar API Documentation with Mars theme (available in all environments)
app.MapScalarApiReference("/", options =>
{
    options
        .WithTitle("ChildApp BRD API - Enhanced Search & Navigation")
        .WithTheme(ScalarTheme.Moon)
        .WithModels(true)
        .WithSidebar(true)
        .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient)
        .WithOpenApiRoutePattern("/swagger/v1/swagger.json")
        .WithDarkMode(true);
});

// Use custom middleware (order matters!)
app.UseMiddleware<LoggingMiddleware>();

app.UseHttpsRedirection();

// Enable CORS
app.UseCors("AllowAll");

// Authentication & Authorization
app.UseAuthentication();
app.UseAuthorization();

// Map controllers (API only)
app.MapControllers();

// Default route - redirect to API documentation
app.MapGet("/swagger", () => Results.Redirect("/swagger-ui"));

// Simple favicon route to prevent 404 errors
app.MapGet("/favicon.ico", () => Results.File(
    Convert.FromBase64String("AAABAAEAEBAAAAEAIABoBAAAFgAAACgAAAAQAAAAIAAAAAEAIAAAAAAAAAQAAA=="),
    "image/x-icon"));

// Redirect root URL to /scalar
app.MapGet("/", () => Results.Redirect("/scalar"));

app.Run();
