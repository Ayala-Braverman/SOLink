using Auction.Service.Repositories;
using Core.Interfaces.Repositories;
using Auction.Service.Services;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// הזרקת ה־DbContext עם החיבור למסד הנתונים
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// הזרקת הרפוזיטוריז
builder.Services.AddScoped<IAuctionRepository, AuctionRepository>();
builder.Services.AddScoped<IBidRepository, BidRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

// הזרקת ה־RepositoryManager
builder.Services.AddScoped<IRepositoryManager, RepositoryManager>();

// הזרקת השירותים
builder.Services.AddScoped<IAuctionService, AuctionService>();
builder.Services.AddScoped<IBidService, BidService>();
builder.Services.AddScoped<IUserService, UserService>();

// הוספת Swagger
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Auction API",
        Version = "v1",
        Description = "API for Auction system"
    });
});

var app = builder.Build();

// הפעלת Swagger UI
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Auction API v1");
    c.RoutePrefix = string.Empty;  // Swagger UI יהיה זמין בכתובת הבית
});

app.MapGet("/", () => "Hello World!");

app.Run();