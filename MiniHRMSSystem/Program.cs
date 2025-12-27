using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using MiniHRMSSystem.Data;
using MiniHRMSSystem.Seed;
using MiniHRMSSystem.Models;
using MiniHRMSSystem.Services.Interfaces.Accounts;
using MiniHRMSSystem.Services.Implementations.Accounts;
var builder = WebApplication.CreateBuilder(args);
//Register Services
builder.Services.AddScoped<IAccountService,AccountService>();
builder.Services.AddScoped<IUserService,UserService>();

builder.Services.AddDbContext<Hdbcontext>(items=>items.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
// Add services to the container.
builder.Services.AddControllersWithViews();
// Add Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
})
.AddEntityFrameworkStores<Hdbcontext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login"; // Login page
    options.AccessDeniedPath = "/Account/AccessDenied";
});

var app = builder.Build();

//Role Seed
using(var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await RoleSeeder.SeedRolesAsync(services);
}


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// AREA routing
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}"
);

//Default Route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
