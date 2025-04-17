
using GymManagement.Data;
using GymManagement.Models;
using GymManagement.Models.Repository;
using GymManagement.Models.Repository.IRepositry;
using GymManagement.Models.Repositry;
using GymManagement.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configure Entity Framework Core with SQL Server.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity setup using ApplicationUser and IdentityRole.
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// Configure Identity cookie settings for auto-logout.
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.ExpireTimeSpan = TimeSpan.FromMinutes(15); // 15-minute timeout
    options.SlidingExpiration = true; // Reset timeout on activity
    options.LoginPath = "/Identity/Account/Login"; // Redirect to login page
    options.LogoutPath = "/Identity/Account/Login"; // Redirect directly to login page
});

// Register repositories.
builder.Services.AddScoped<IAccessTypeRepository, AccessTypeRepository>();
builder.Services.AddScoped<IExpenseCategoryRepository, ExpenseCategoryRepository>();
builder.Services.AddScoped<IExpenseRepository, ExpenseRepository>();
//builder.Services.AddScoped<ExpenseReportService>(); 
builder.Services.AddScoped<IAttendanceRepository, AttendanceRepository>();
builder.Services.AddScoped<IMemberRepository, MemberRepository>();
builder.Services.AddScoped<IBookingRepository, BookingRepository>();
builder.Services.AddScoped<ITrainerRepository, TrainerRepository>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
builder.Services.AddScoped<IGymClassRepository, GymClassRepository>();
builder.Services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequireAdminRole",
        policy => policy.RequireRole("Admin"));
    options.AddPolicy("RequireManagementRole",
        policy => policy.RequireRole("Admin", "Manager"));
    options.AddPolicy("RequireStaffRole",
        policy => policy.RequireRole("Admin", "Manager", "Staff"));
});
// Register UnitOfWork.
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
// In Program.cs (or ConfigureServices in Startup.cs)
builder.Services.AddHostedService<PaymentStatusService>();
// Register the IEmailSender implementation.
builder.Services.AddTransient<IEmailSender, EmailSender>();

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// Add session management with 15-minute timeout.
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(15); // 15-minute session timeout
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Build the application.
var app = builder.Build();

// Middleware to redirect unauthorized users to the login page.
app.Use(async (context, next) =>
{
    await next();
    if (context.Response.StatusCode == 401 || !context.User.Identity.IsAuthenticated) // Unauthorized or session expired
    {
        context.Response.Redirect("/Identity/Account/Login");
    }
});

// Add logging services.
builder.Services.AddLogging();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// Use session middleware.
app.UseSession();

// Authentication and Authorization middleware.
app.UseAuthentication();
app.UseAuthorization();

// Seed roles and admin user.
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    await SeedRolesAndAdminAsync(roleManager, userManager);
}

// Set up default route.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .RequireAuthorization(); // Require authorization for all routes

app.MapRazorPages(); // Ensure Razor Pages for Identity

// Redirect unauthorized access to the login page.
app.UseStatusCodePagesWithReExecute("/Identity/Account/Login");

app.Run();

// Function to seed roles & create an admin user.
async Task SeedRolesAndAdminAsync(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager)
{
    // Define roles, including "Trainer".
    var roles = new[] { "Admin", "Manager", "Cashier", "Member", "Trainer" };

    // Create roles if they don't exist.
    foreach (var role in roles)
    {
         if (!await roleManager.RoleExistsAsync(role))
        {
            var identityRole = new IdentityRole(role);
            await roleManager.CreateAsync(identityRole);
        }
    }

    // Create default admin user if not exists.
    string adminEmail = "admin@gym.com";
    string adminPassword = "Admin@123"; // Change this password in production!

    var adminUser = await userManager.FindByEmailAsync(adminEmail);
    if (adminUser == null)
    {
        var newAdmin = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(newAdmin, adminPassword);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(newAdmin, "Admin");
        }
    }
}
