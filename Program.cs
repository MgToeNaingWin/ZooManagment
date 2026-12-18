using Microsoft.EntityFrameworkCore;
using NLog.Web;
using ZooProject.Data;
using ZooProject.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// ------------------ SQLite Connection ------------------
var dbPath = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
    "zoo.db" // database file will be stored in Documents folder
);

var connectionString = $"Data Source={dbPath}";
builder.Services.AddDbContext<ZooContext>(options =>
    options.UseSqlite(connectionString));
// --------------------------------------------------------

// Register repository
builder.Services.AddScoped<IRepository, ZooRepository>();

// Configure logging
builder.Logging.ClearProviders();
builder.Host.UseNLog();

var app = builder.Build();

// ------------------ Ensure database is created ------------------
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ZooContext>();
    // Remove the line below if you want to keep your data between runs
    // dbContext.Database.EnsureDeleted();
    dbContext.Database.EnsureCreated();
}
// ----------------------------------------------------------------

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Display}/{action=DisplayTop2}/{id?}");

app.Run();
