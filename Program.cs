using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

var builder = WebApplication.CreateBuilder(args);

// Add MVC services
builder.Services.AddControllersWithViews();

// Database setup - Connecting to MySQL
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))
    )
);

// Session config - This keeps users logged in for up to 2 hours
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(2);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Create the Admin user automatically on startup
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        
        // Ensure the database and tables exist before seeding
        context.Database.EnsureCreated();
        
        // Check if the admin account is already there to avoid duplicates
        if (!context.Users.Any(u => u.Email == "admin@gmail.com"))
        {
            context.Users.Add(new User
            {
                FirstName = "System",
                LastName = "Admin",
                Email = "admin@gmail.com",
                Password = "12345678", 
                Role = "Admin" 
            });
            context.SaveChanges();
        }
    }
    catch (Exception ex)
    {
        // This will show in your console if the database connection fails
        Console.WriteLine("Error seeding the Admin user: " + ex.Message);
    }
}

// Error handling for production
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Middleware - Session MUST come before Authorization
app.UseSession();
app.UseAuthorization();

// Default route (Home/Index)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();