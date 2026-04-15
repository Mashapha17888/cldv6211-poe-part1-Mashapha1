using EventEase_POE.Data;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add this line to increase max file size for uploads
builder.Services.Configure<FormOptions>(options =>
{
    options.ValueLengthLimit = int.MaxValue;
    options.MultipartBodyLengthLimit = 10 * 1024 * 1024; // 10MB
});

// MVC
builder.Services.AddControllersWithViews();

// DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Ensure upload directories exist
var imagesFolder = Path.Combine(app.Environment.WebRootPath, "images");
var eventsFolder = Path.Combine(imagesFolder, "events");
var venuesFolder = Path.Combine(imagesFolder, "venues");

if (!Directory.Exists(imagesFolder))
    Directory.CreateDirectory(imagesFolder);
if (!Directory.Exists(eventsFolder))
    Directory.CreateDirectory(eventsFolder);
if (!Directory.Exists(venuesFolder))
    Directory.CreateDirectory(venuesFolder);

app.UseStaticFiles();
app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();