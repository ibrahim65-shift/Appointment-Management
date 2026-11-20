using AppointmentManagement.API.Middleware;
using AppointmentManagement.API.Services;
using AppointmentManagement.Business;
using AppointmentManagement.Business.Common.CurrentUser;
using AppointmentManagement.Business.Common.Jwt;
using AppointmentManagement.DataAccess;
using AppointmentManagement.DataAccess.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Reflection;
using System.Text;
using System.Threading.RateLimiting;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.AspNetCore.Hosting", Serilog.Events.LogEventLevel.Information)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("Logs/app-log-.txt", rollingInterval: RollingInterval.Day, retainedFileCountLimit: 30)
    .CreateLogger();

try
{
    Log.Information("Starting web application...");

    var builder = WebApplication.CreateBuilder(args);

    // ==================
    // Logging
    // ==================
    builder.Host.UseSerilog();

    // ==================
    // DataBase
    // ==================
    builder.Services.AddDbContext<AppointmentManagementDbContext>(options =>
    {
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));

        if (builder.Environment.IsDevelopment())
        {
            options.LogTo(Console.WriteLine, LogLevel.Information).EnableSensitiveDataLogging();
        }
    });

    // ==================
    // Services & DI
    // ==================
    builder.Services.AddBusiness(builder.Configuration);
    builder.Services.AddHttpClient();
    builder.Services.AddMemoryCache();
    builder.Services.AddDataAccess();

    // ==================
    // Current User
    // ==================
    builder.Services.AddHttpContextAccessor();
    builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

    // ==================
    // CORS Policy
    // ==================
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("DefaultCorsPolicy", policy =>
        {
            policy.WithOrigins("https://yourdomain.com", "http://localhost:3000")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
    });

    // ==================
    // Rate Limiting
    // ==================

    builder.Services.AddRateLimiter(options =>
    {
        options.AddFixedWindowLimiter("AuthPolicy", opt =>
        {
            opt.PermitLimit = 5;                    
            opt.Window = TimeSpan.FromMinutes(1);   
            opt.QueueLimit = 0;                     
            opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        });

        options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    });

    // ==================
    // Authentication
    // ==================
    var jwtSettings = builder.Configuration.GetSection("JwtSettings")
        .Get<JwtSettings>() ?? throw new InvalidOperationException("Jwt settings are missing.");

    var secretKeyBytes = Encoding.UTF8.GetBytes(jwtSettings.SecretKey);
    if (secretKeyBytes.Length < 32)
    {
        throw new InvalidOperationException("JWT SecretKey must be at least 256 bits (32 bytes) long for security compliance.");
    }

    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
       .AddJwtBearer(options =>
       {
           options.TokenValidationParameters = new TokenValidationParameters
           {
               ValidateIssuer = true,
               ValidIssuer = jwtSettings.Issuer,

               ValidateAudience = true,
               ValidAudience = jwtSettings.Audience,

               ValidateIssuerSigningKey = true,
               IssuerSigningKey = new SymmetricSecurityKey(secretKeyBytes),

               ValidateLifetime = true,
               ClockSkew = TimeSpan.Zero
           };
       });

    builder.Services.AddAuthorization();

    // ==================
    // Localization
    // ==================
    var supportedCultures = new[] { "en", "ar" };
    var localizationOptions = new RequestLocalizationOptions()
        .SetDefaultCulture("en")
        .AddSupportedCultures(supportedCultures)
        .AddSupportedUICultures(supportedCultures);

    builder.Services.AddControllers();
    builder.Services.AddLocalization();

    // ==================
    // Swagger / OpenAPI
    // ==================
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "Bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "أدخل الـ Token مباشرة (Swagger سيضيف كلمة Bearer تلقائياً)"
        });

        options.AddSecurityRequirement(new OpenApiSecurityRequirement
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

        // 3. Language Filter
        options.OperationFilter<AcceptLanguageHeaderFilter>();

        var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
        var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

        if (File.Exists(xmlPath))
            options.IncludeXmlComments(xmlPath);
    });

    var app = builder.Build();

    // ==================
    // HTTP Request Pipeline
    // ==================

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseSerilogRequestLogging();

    app.UseRequestLocalization(localizationOptions);

    app.Use(async (context, next) =>
    {
        context.Response.Headers["X-Content-Type-Options"] = "nosniff";
        context.Response.Headers["X-Frame-Options"] = "DENY";
        context.Response.Headers["X-XSS-Protection"] = "1; mode=block";
        context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
        await next();
    });

    app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

    app.UseHttpsRedirection();

    app.UseCors("DefaultCorsPolicy");

    app.UseRateLimiter();

    app.UseAuthentication();

    app.UseAuthorization();

    app.MapControllers(); 

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly!");
}
finally
{
    Log.CloseAndFlush();
}