using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using VideoGameCharacterApi.Data;
using VideoGameCharacterApi.Middlewares;
using VideoGameCharacterApi.Models;
using VideoGameCharacterApi.Services;
using Serilog;
using VideoGameCharacterApi.Services.Interfaces;
using QuestPDF.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSingleton<DapperContext>();

QuestPDF.Settings.License = LicenseType.Community;

//builder.Services.AddScoped<ReportService>();
//builder.Services.AddScoped<IVideoGameCharacterService, VideoGameCharacterService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)),

        // untuk testing (UBAH JADI 1 MENIT SAAT PRODUCTION)
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, "api.xml"));  
});

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

var app = builder.Build();

app.UseHttpsRedirection();

app.UseMiddleware<ExceptionMiddleware>();

// buat folder untuk simpan gambar char jika belum ada foldernya
var resourcesPath = Path.Combine(builder.Environment.ContentRootPath, "Resources");

if (!Directory.Exists(resourcesPath))
{
    Directory.CreateDirectory(resourcesPath);
    //Directory.CreateDirectory(Path.Combine(resourcesPath, "Images"));
}

//app.UseStaticFiles(new StaticFileOptions
//{
//    FileProvider = new PhysicalFileProvider(resourcesPath),
//    RequestPath = "/Resources"
//});

//// izinkan frontend akses ke folder resources (image char)
//app.UseStaticFiles(new StaticFileOptions
//{
//    FileProvider = new PhysicalFileProvider(Path.Combine(builder.Environment.ContentRootPath, "Resources")),
//    RequestPath = "/Resources"
//});

app.UseSwagger();
app.UseSwaggerUI();

// untuk auth login
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
