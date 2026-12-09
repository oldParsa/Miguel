using COMP2139_ICE.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using COMP2139_ICE.Services;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(services));

builder.Services.AddMemoryCache();
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddRazorPages();
builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddSingleton<IEmailSender, EmailSender>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    // Retrieve RoleManager and UserManager services from the service provider.
    // These services are essential for interacting with the Identity system for roles and users.
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

    // Define the application's roles. These roles will be created if they don't already exist.
    string[] roles = { "Admin", "Manager", "User" };

    // Iterate through each defined role.
    foreach (var role in roles)
    {
        // Check if the role already exists. If not, create it.
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));
    }

    // Create default admin user
    // This section attempts to find an admin user by a predefined email.
    // If no admin user is found, a new one is created and assigned the "Admin" role.
    var adminEmail = "main@main.com";
    var admin = await userManager.FindByEmailAsync(adminEmail);

    // If the admin user does not exist, create a new IdentityUser instance.
    if (admin == null)
    {
        admin = new IdentityUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true // Mark email as confirmed to allow immediate login.
        };

        // Create the admin user with a specified password.
        await userManager.CreateAsync(admin, "P@ssw0rd");
        // Assign the newly created user to the "Admin" role.
        await userManager.AddToRoleAsync(admin, "Admin");
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/Home/NotFound/{0}");
app.UseSerilogRequestLogging();
app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();
app.MapStaticAssets();

// Lab 7: area routing must precede the default route.
app.MapControllerRoute(
        name: "area", 
        pattern: "{area:exists}/{controller=Project}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets(); 

app.MapRazorPages();
app.Run();