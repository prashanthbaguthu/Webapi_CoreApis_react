using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using NLog;
using NLog.Web;
using Serilog;

using Webapi_CoreApis.Hubs;
using Webapi_CoreApis.Data;
using Webapi_CoreApis.Services;
using Webapi_CoreApis.Interfaces;
using EmployeeAPI.Extensions;
using YourNamespace.Middlewares;

var logger = LogManager.Setup()
    .LoadConfigurationFromFile("nlog.config")
    .GetCurrentClassLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    // =========================================
    // Logging Setup
    // =========================================
    builder.Logging.ClearProviders();
    builder.Host.UseNLog();
    builder.Host.UseSerilog();

    // =========================================
    //  Database Configuration
    // =========================================
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(
            builder.Configuration.GetConnectionString("DefaultConnection")
        )
    );

    // =========================================
    //  Dependency Injection
    // =========================================
    builder.Services.AddApplicationServices();

    // =========================================
    //  Controllers
    // =========================================
    builder.Services.AddControllers();

    // =========================================
    //  SignalR
    // =========================================
    builder.Services.AddSignalR();

    // =========================================
    // JWT Authentication Setup
    // =========================================
    var jwtSettings = builder.Configuration.GetSection("Jwt");
    var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]);

    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer = jwtSettings["Issuer"],
                ValidAudience = jwtSettings["Audience"],

                IssuerSigningKey = new SymmetricSecurityKey(key)
            };

            // IMPORTANT: Enable JWT for SignalR
            options.Events = new JwtBearerEvents
            {
                OnMessageReceived = context =>
                {
                    var accessToken = context.Request.Query["access_token"];
                    var path = context.HttpContext.Request.Path;

                    if (!string.IsNullOrEmpty(accessToken) &&
                        path.StartsWithSegments("/chatHub"))
                    {
                        context.Token = accessToken;
                    }

                    return Task.CompletedTask;
                }
            };
        });

    builder.Services.AddAuthorization();

    // =========================================
    //  Register Services
    // =========================================
    builder.Services.AddScoped<JwtService>();
    builder.Services.AddScoped<IUserService, UserService>();

    // =========================================
    //  Swagger with JWT Support
    // =========================================
    builder.Services.AddEndpointsApiExplorer();

    builder.Services.AddSwaggerGen(options =>
    {
        options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
            Scheme = "Bearer",
            BearerFormat = "JWT",
            In = Microsoft.OpenApi.Models.ParameterLocation.Header,
            Description = "Enter JWT Token like: Bearer {your_token}"
        });

        options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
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

    // =========================================
    // CORS (Required for React + SignalR)
    // =========================================
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowReact", policy =>
            policy.WithOrigins("http://localhost:3000") // React URL
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials()
        );
    });

    // =========================================
    //  Build App
    // =========================================
    var app = builder.Build();

    // =========================================
    //  Global Exception Middleware
    // =========================================
    app.UseMiddleware<ExceptionMiddleware>();

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

   // app.UseHttpsRedirection();

    app.UseRouting();

    app.UseCors("AllowReact");

    app.UseAuthentication();
    app.UseAuthorization();

    // =========================================
    //  Map Controllers
    // =========================================
    app.MapControllers();

    // =========================================
    //  Map SignalR Hub
    // =========================================
    app.MapHub<ChatHub>("/chatHub");

    app.Run();
}
catch (Exception ex)
{
    logger.Fatal(ex, "Application crashed!");
    throw;
}
finally
{
    LogManager.Shutdown();
}