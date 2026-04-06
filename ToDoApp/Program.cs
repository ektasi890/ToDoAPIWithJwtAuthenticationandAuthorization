using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Text;
using ToDoApp.Configuration;
using Microsoft.IdentityModel.Tokens;
using ToDoApp;
using Microsoft.EntityFrameworkCore;
using ToDoApp.Contract;
using ToDoApp.Service;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//connection string configuration.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

//configure dependency injection for repository
builder.Services.AddScoped<IItemDataRepository, ItemDataRepository>();


builder.Services.Configure<JwtConfig>(
    builder.Configuration.GetSection("JwtConfig"));

//authentication
// Configures JWT Bearer authentication for the application.
//
// This section sets up authentication using JSON Web Tokens (JWT) with the following steps:
// - Sets the default authentication, scheme, and challenge scheme to JWT Bearer.
// - Configures JWT Bearer options, including:
//   - Retrieves the secret key from configuration ("JwtConfig:Secret") and uses it to validate token signatures.
//   - Enables token saving for future reference.
//   - Sets token validation parameters:
//     - Validates the signing key using the provided secret.
//     - Disables issuer and audience validation (tokens are accepted regardless of issuer/audience).
//     - Does not require an explicit expiration time, but validates token lifetime.
//
// This enables secure authentication for API endpoints using JWT tokens.
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;

}).AddJwtBearer(jwt =>
{
    var key = Encoding.ASCII.GetBytes(builder.Configuration["JwtConfig:Secret"]!);
    jwt.SaveToken = true;
    jwt.TokenValidationParameters=new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false,
        ValidateAudience = false,
        RequireExpirationTime = false,
        ValidateLifetime = true
    };
});

// Configures ASP.NET Core Identity with default settings and Entity Framework Core store.
//
// This section registers the default identity system for user authentication and management using `IdentityUser`.
// - `AddDefaultIdentity<IdentityUser>()` sets up the default identity system with basic user functionality.
// - The lambda configures identity options, requiring users to confirm their account (e.g., via email) before signing in.
// - `AddEntityFrameworkStores<ApplicationDbContext>()` specifies that identity data (users, roles, claims, etc.)
//   will be stored in the application's database using Entity Framework Core and the `ApplicationDbContext`.
//
// This enables secure user registration, login, and management features for the application.

builder.Services.AddDefaultIdentity<IdentityUser>(Options => Options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
