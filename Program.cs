using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Подключение SQLite + EF Core
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Регистрация собственного сервиса (Scoped)
builder.Services.AddScoped<IUserService, UserService>();

var app = builder.Build();

// Инициализация БД при старте
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// 3. Основной endpoint: /api/users
app.MapGet("/api/users", async (IUserService userService, IConfiguration config) =>
{
    var users = await userService.GetFormattedUsersAsync();
    return Results.Ok(new
    {
        AppName = config["AppName"],
        Version = config["Version"],
        Data = users
    });
});

// 4. Бонусный endpoint: /api/config (+0.5 балла)
app.MapGet("/api/config", (IConfiguration config) => Results.Ok(new
{
    AppName = config["AppName"],
    Version = config["Version"],
    MaxItems = config["MaxItems"] ?? "100",
    ConnectionString = config.GetConnectionString("DefaultConnection")
}));

app.Run();
