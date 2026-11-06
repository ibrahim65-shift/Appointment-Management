using AppointmentManagement.API.Middleware;
using AppointmentManagement.API.Services;
using AppointmentManagement.Business;
using AppointmentManagement.Business.Common.CurrentUser;
using AppointmentManagement.Business.Common.Jwt;
using AppointmentManagement.Business.Services;
using AppointmentManagement.DataAccess;
using AppointmentManagement.DataAccess.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Text;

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
    // logging
    // ==================

    builder.Host.UseSerilog();


    // ==================
    // DataBase
    // ==================

    builder.Services.AddDbContext<AppointmentManagementDbContext>(options =>
   {
       options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
       options.LogTo(Console.WriteLine, LogLevel.Information).EnableSensitiveDataLogging();
   });
   
   // ==================
   // Services
   // ==================
   
    builder.Services.AddBusiness(builder.Configuration);
    builder.Services.AddHttpClient();
    builder.Services.AddMemoryCache();
    builder.Services.AddScoped<TestService>();
   
   // ==================
   // Repositories
   // ==================
   
    builder.Services.AddDataAccess();

    // ==================
    // Current User
    // ==================

    builder.Services.AddHttpContextAccessor();
    builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

    // ==================
    // Authentication
    // ==================

    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
       .AddJwtBearer(options =>
       {
           var jwtSettings = builder.Configuration.GetSection("JwtSettings")
           .Get<JwtSettings>() ?? throw new InvalidOperationException("Jwt settings are missing.");
   
           options.TokenValidationParameters = new TokenValidationParameters
           {
               ValidateIssuer = true,
               ValidIssuer = jwtSettings.Issuer,
   
               ValidateAudience = true,
               ValidAudience = jwtSettings.Audience,
   
               ValidateIssuerSigningKey = true,
               IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
   
               ValidateLifetime = true,
               ClockSkew = TimeSpan.Zero
           };
       });
   
   builder.Services.AddAuthorization();
   
   //===============
   // Localization
   //===============
   
   var supportedCultures = new[] { "en", "ar" };
   var localizationOptions = new RequestLocalizationOptions()
       .SetDefaultCulture("en")
       .AddSupportedCultures(supportedCultures)
       .AddSupportedUICultures(supportedCultures);
   
   builder.Services.AddControllers();
   builder.Services.AddLocalization();
   
   // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
   builder.Services.AddEndpointsApiExplorer();
   builder.Services.AddSwaggerGen(options =>
   {
       // 1. Security Definition
       options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
       {
           Name = "Authorization",
           Type = SecuritySchemeType.Http,
           Scheme = "Bearer",
           BearerFormat = "JWT",
           In = ParameterLocation.Header,
           Description = "أدخل الـ Token مباشرة (Swagger سيضيف كلمة Bearer تلقائياً)"
       });
   
       // 2. Security Requirement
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
   });
   
   
   var app = builder.Build();
   
   // Configure the HTTP request pipeline.
   if (app.Environment.IsDevelopment())
   {
       app.UseSwagger();
       app.UseSwaggerUI();
   }
   
   app.UseSerilogRequestLogging();
   
   app.UseRequestLocalization(localizationOptions);
   
   app.UseMiddleware<GlobalExceptionHandlingMiddleware>();
   
   app.UseHttpsRedirection();
   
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
