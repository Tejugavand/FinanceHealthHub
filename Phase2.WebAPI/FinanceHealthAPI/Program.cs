using System.Text;

using FinanceHealthAPI.Data;
using FinanceHealthAPI.Repositories;
using FinanceHealthAPI.Services;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);


// -----------------------------
// CORS Configuration
// -----------------------------
builder.Services.AddCors(options =>
{
    options.AddPolicy("BlazorPolicy", policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:5136",   // Frontend HTTP (primary)
                "https://localhost:7135",  // Frontend HTTPS
                "http://localhost:5173",
                "https://localhost:5174",
                "http://localhost:5000",
                "https://localhost:5001",
                "http://localhost:7000",
                "https://localhost:7001"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});


// -----------------------------
// Controllers & API Services
// -----------------------------
builder.Services.AddControllers();

builder.Services.AddHttpClient();

builder.Services.AddEndpointsApiExplorer();


// -----------------------------
// Swagger + JWT Configuration
// -----------------------------
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Finance & Health Hub API",
        Version = "v1"
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter JWT Token like: Bearer eyJhbGciOi..."
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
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


// -----------------------------
// Database Configuration
// -----------------------------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));


// -----------------------------
// JWT Authentication
// -----------------------------
var jwtKey = builder.Configuration["Jwt:Key"]!;

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"],

            ValidAudience = builder.Configuration["Jwt:Audience"],

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey)
            )
        };
    });

builder.Services.AddAuthorization();


// NOTE: HTTPS redirection is intentionally NOT configured here.
// Running without a dev certificate or with a mis-matched port causes the
// "Failed to determine the https port" warning and breaks CORS preflight.
// When you need HTTPS in production, configure it properly via environment
// variables or the correct port below.
//
// builder.Services.AddHttpsRedirection(options =>
// {
//     options.HttpsPort = 7009;   // must match the backend's HTTPS port in launchSettings.json
// });


// -----------------------------
// Repositories
// -----------------------------
builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.AddScoped<IAccountRepository, AccountRepository>();

builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();

builder.Services.AddScoped<IBudgetRepository, BudgetRepository>();

builder.Services.AddScoped<IGoalRepository, GoalRepository>();

builder.Services.AddScoped<IHealthLogRepository, HealthLogRepository>();


// -----------------------------
// Business Services
// -----------------------------
builder.Services.AddScoped<AuthService>();

builder.Services.AddScoped<AccountService>();

builder.Services.AddScoped<TransactionService>();

builder.Services.AddScoped<BudgetService>();

builder.Services.AddScoped<HealthLogService>();

builder.Services.AddScoped<GoalService>();

builder.Services.AddScoped<AiAdvisorService>();


var app = builder.Build();


// -----------------------------
// Database Migration + Seed
// -----------------------------
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    await db.Database.MigrateAsync();

    await SeedData.SeedAsync(db);
}


// -----------------------------
// Swagger Middleware
// -----------------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint(
            "/swagger/v1/swagger.json",
            "Finance & Health Hub API v1"
        );
    });
}


// -----------------------------
// Middleware Pipeline
// ORDER MATTERS:
//   CORS must come BEFORE authentication so that preflight OPTIONS requests
//   receive proper CORS headers instead of being redirected or rejected.
// -----------------------------
app.UseCors("BlazorPolicy");

// app.UseHttpsRedirection();  // Disabled in development to avoid CORS preflight breakage

app.UseAuthentication();

app.UseAuthorization();


// -----------------------------
// Controllers
// -----------------------------
app.MapControllers();


// -----------------------------
// Run Application
// -----------------------------
app.Run();