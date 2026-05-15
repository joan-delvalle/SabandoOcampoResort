using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using SabandoOcampoResort.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
    options.AddPolicy("StaffOrAdmin", policy => policy.RequireRole("Admin", "Staff"));
});

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapControllers();

// Auto-setup database and seed data on every startup.
using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    try
    {
        // Check if the database server is reachable first.
        bool canConnect = db.Database.CanConnect();

        if (!canConnect)
        {
            // Brand new database — create all tables now.
            db.Database.EnsureCreated();
            logger.LogInformation("Database created successfully.");
        }
        else
        {
            // Database already exists — make sure any missing tables are created
            // without throwing an error if they already exist.
            db.Database.EnsureCreated();
            logger.LogInformation("Database already exists.");
        }
    }
    catch (Exception ex)
    {
        var logger2 = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger2.LogWarning("EnsureCreated warning (tables may already exist): {Message}", ex.Message);
        // Not fatal — tables may already exist from a previous run. Continue to seeding.
    }

    // Always attempt to seed users — the seeder skips if users already exist.
    try
    {
        await DbSeeder.SeedUsersAsync(db);
        logger.LogInformation("User seeding complete.");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Failed to seed default users. " +
            "Try deleting the database and running again.");
    }
}

app.Run();
