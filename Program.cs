using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RoleBasedLeaveManagement.Data;
using RoleBasedLeaveManagement.Models;
using RoleBasedLeaveManagement.Services;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddIdentity<User, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddControllersWithViews();


builder.Services.AddScoped<ILeaveService, LeaveService>();
var app = builder.Build();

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

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");
// Seed roles and admin user
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();

    // Create roles
    string[] roleNames = { "Admin", "Manager", "Employee" };
    foreach (var roleName in roleNames)
    {
        if (!await roleManager.RoleExistsAsync(roleName))
        {
            await roleManager.CreateAsync(new IdentityRole(roleName));
        }
    }



    // Create admin user
    var adminEmail = "admin@company.com";
    var adminUser = await userManager.FindByEmailAsync(adminEmail);
    if (adminUser == null)
    {
        adminUser = new User
        {
            UserName = adminEmail,
            Email = adminEmail,
            FirstName = "Admin",
            LastName = "User",
            Role = "Admin"
        };
        await userManager.CreateAsync(adminUser, "Admin123!");
        await userManager.AddToRoleAsync(adminUser, "Admin");
    }

    var managerUser = new User
    {
        UserName = "manager@company.com",
        Email = "manager@company.com",
        FirstName = "Jane",
        LastName = "Smith",
        Role = "Manager",
        ManagerId = null
    };

    await userManager.CreateAsync(managerUser, "Manager123!");
    await userManager.AddToRoleAsync(managerUser, "Manager");
    var employeeUser = new User
    {
        UserName = "employee@company.com",
        Email = "employee@company.com",
        FirstName = "John",
        LastName = "Doe",
        Role = "Employee"
         // Set to their manager's ID
    };

    await userManager.CreateAsync(employeeUser, "Employee123!");
    await userManager.AddToRoleAsync(employeeUser, "Employee");
}
    app.Run();
