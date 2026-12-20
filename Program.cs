using JwtLearning.Api.Data;
using JwtLearning.Api.DTOs;
using JwtLearning.Api.Endpoints;
using JwtLearning.Api.Models;
using JwtLearning.Api.Services;
using JwtLearning.Api.Configuration;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();

builder.Services
    .AddOptions<JwtOptions>()
    .Bind(builder.Configuration.GetSection(JwtOptions.SectionName))
    .Validate(options => !string.IsNullOrWhiteSpace(options.Issuer), "Jwt:Issuer is required.")
    .Validate(options => !string.IsNullOrWhiteSpace(options.Audience), "Jwt:Audience is required.")
    .Validate(options => !string.IsNullOrWhiteSpace(options.SigningKey), "Jwt:SigningKey is required.")
    .Validate(options => options.SigningKey.Length >= 32, "Jwt:SigningKey must contain at least 32 characters.")
    .Validate(options => options.AccessTokenMinutes > 0, "Jwt:AccessTokenMinutes must be positive.")
    .ValidateOnStart();

var jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>();
if (jwtOptions is null)
{
    throw new InvalidOperationException("Jwt configuration is missing.");
}

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtOptions.SigningKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSingleton<IPasswordHasher<AppUser>, PasswordHasher<AppUser>>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<INoteService, NoteService>();
builder.Services.AddSingleton<IJwtTokenService, JwtTokenService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseStatusCodePages();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }))
    .WithName("Health")
    .WithSummary("Checks API availability")
    .Produces(StatusCodes.Status200OK);

app.MapPost("/api/auth/register",
    async Task<Results<Created<AuthResponse>, Conflict>> (
        RegisterRequest request,
        IAuthService authService,
        CancellationToken cancellationToken) =>
    {
        var response = await authService.RegisterAsync(request, cancellationToken);
        return response is null
            ? TypedResults.Conflict()
            : TypedResults.Created($"/api/auth/users/{response.Id}", response);
    })
    .WithName("Register")
    .WithSummary("Registers a new user")
    .Produces<AuthResponse>(StatusCodes.Status201Created)
    .Produces(StatusCodes.Status409Conflict)
    .ProducesValidationProblem();

app.MapPost("/api/auth/login",
    async Task<Results<Ok<LoginResponse>, UnauthorizedHttpResult>> (
        LoginRequest request,
        IAuthService authService,
        IJwtTokenService jwtTokenService,
        CancellationToken cancellationToken) =>
    {
        var response = await authService.LoginAsync(request, cancellationToken);
        return response is null
            ? TypedResults.Unauthorized()
            : TypedResults.Ok(jwtTokenService.CreateToken(response));
    })
    .WithName("Login")
    .WithSummary("Signs in an existing user")
    .Produces<LoginResponse>(StatusCodes.Status200OK)
    .Produces(StatusCodes.Status401Unauthorized)
    .ProducesValidationProblem();

app.MapGet("/api/me", (ClaimsPrincipal user) =>
{
    var id = user.FindFirstValue(JwtRegisteredClaimNames.Sub);
    var name = user.FindFirstValue(JwtRegisteredClaimNames.Name);
    var email = user.FindFirstValue(JwtRegisteredClaimNames.Email);

    return TypedResults.Ok(new
    {
        id,
        name,
        email
    });
})
    .RequireAuthorization()
    .WithName("GetCurrentUser")
    .WithSummary("Returns the authenticated user's JWT claims")
    .Produces(StatusCodes.Status200OK)
    .Produces(StatusCodes.Status401Unauthorized);

app.MapNoteEndpoints();

app.Run();
