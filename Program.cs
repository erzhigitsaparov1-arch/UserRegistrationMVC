
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UserRegistrationMVC.Models;
using UserRegistrationMVC.Data;

var builder = WebApplication.CreateBuilder(args);

// MVC қызметтері
builder.Services.AddControllersWithViews();

// Дерекқорды қосу
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// ASP.NET Core Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Құпиясөз талаптары
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// Қосымшаны құру
var app = builder.Build();

// Admin және Student рөлдерін автоматты түрде құру
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();

    await DbInitializer.SeedRolesAsync(roleManager);
}

// Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Authentication міндетті түрде Authorization-нан бұрын
app.UseAuthentication();
app.UseAuthorization();

// Маршрут
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
