using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using NLog;
using NLog.Web;
using Serilog;

using Webapi_CoreApis.Data;
using Webapi_CoreApis.Services;          // ✅ JwtService + UserService
using Webapi_CoreApis.Interfaces;        // ✅ IUserService
using EmployeeAPI.Extensions;
using YourNamespace.Middlewares;

var logger = LogManager.Setup()
    .LoadConfigurationFromFile("nlog.config")
    .GetCurrentClassLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    // ===============================
    // ✅ Logging Setup
    // ===============================
    builder.Logging.ClearProviders();
    builder.Host.UseNLog();
    builder.Host.UseSerilog();

    // ===============================
    // ✅ Database Connection
    // ===============================
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(
            builder.Configuration.GetConnectionString("DefaultConnection")
        )
    );

    // ===============================
    // ✅ Dependency Injection (Your Extension)
    // ===============================
    builder.Services.AddApplicationServices();

    // ===============================
    // ✅ Add Controllers
    // ===============================
    builder.Services.AddControllers();

    // ===============================
    // ✅ JWT Authentication Setup
    // ===============================
    var jwtSettings = builder.Configuration.GetSection("Jwt");
    var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]);

    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                // ✅ Validate Token
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                // ✅ Issuer & Audience
                ValidIssuer = jwtSettings["Issuer"],
                ValidAudience = jwtSettings["Audience"],

                // ✅ Secret Key
                IssuerSigningKey = new SymmetricSecurityKey(key)
            };
        });

    builder.Services.AddAuthorization();

    // ===============================
    // ✅ Register Services for JWT Login
    // ===============================
    builder.Services.AddScoped<JwtService>();                 // ✅ Token Generator
    builder.Services.AddScoped<IUserService, UserService>();  // ✅ DB Login Service

    // ===============================
    // ✅ Swagger + JWT Authorize Button
    // ===============================
    builder.Services.AddEndpointsApiExplorer();

    builder.Services.AddSwaggerGen(options =>
    {
        options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http, // ✅ Correct Type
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

    // ===============================
    // ✅ CORS Policy
    // ===============================
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowAll", policy =>
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod()
        );
    });

    // ===============================
    // ✅ Build App
    // ===============================
    var app = builder.Build();

    // ===============================
    // ✅ Global Exception Middleware
    // ===============================
    app.UseMiddleware<ExceptionMiddleware>();

    // ===============================
    // ✅ Swagger Only in Development
    // ===============================
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    // ===============================
    // ✅ Middleware Pipeline Order
    // ===============================
    app.UseHttpsRedirection();

    app.UseCors("AllowAll");

    // ✅ JWT Must Come Before Authorization
    app.UseAuthentication();
    app.UseAuthorization();

    // ===============================
    // ✅ Map Controllers
    // ===============================
    app.MapControllers();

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
