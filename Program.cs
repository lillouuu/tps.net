using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp2526.Data;
using AspCoreFirstApp2526.Services;
using AspCoreFirstApp2526.Repositories;
using AspCoreFirstApp2526.Models;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// DbContexts
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDbContext<RentalDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection2")));

builder.Services.AddDbContext<AppIdentityDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("IdentityConnection")));

// Identity (users + roles), stored in its own database
builder.Services.AddDefaultIdentity<ApplicationUser>(o => o.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppIdentityDbContext>();

builder.Services.Configure<IdentityOptions>(o =>
{
    o.Password.RequiredLength = 8;
    o.Password.RequireDigit = true;
    o.Password.RequireUppercase = true;
    o.Password.RequireLowercase = true;
    o.Password.RequireNonAlphanumeric = false;
});

builder.Services.AddRazorPages();

// Catalogue database repositories
builder.Services.AddScoped<IGenericRepository<Movie>, GenericRepository<Movie, ApplicationDbContext>>();
builder.Services.AddScoped<IGenericRepository<Genre>, GenericRepository<Genre, ApplicationDbContext>>();

// Rental database repositories
builder.Services.AddScoped<IGenericRepository<Customer>, GenericRepository<Customer, RentalDbContext>>();
builder.Services.AddScoped<IGenericRepository<Rental>, GenericRepository<Rental, RentalDbContext>>();
builder.Services.AddScoped<IGenericRepository<MembershipType>, GenericRepository<MembershipType, RentalDbContext>>();

// Unit of Work
builder.Services.AddScoped(typeof(IUnitOfWork<>), typeof(UnitOfWork<>));

// Specific repositories
builder.Services.AddScoped<IMovieRepository, MovieRepository>();
builder.Services.AddSingleton<IReviewRepository, ReviewRepository>(); // Mongo client is thread-safe

// Services
builder.Services.AddScoped<IMovieService, MovieService>();
builder.Services.AddScoped<IRentalService, RentalService>();
builder.Services.AddScoped<IGenreService, GenreService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();

var app = builder.Build();

// Seed roles (Admin, Customer) and the admin account
using (var scope = app.Services.CreateScope())
{
    await IdentitySeeder.SeedAsync(scope.ServiceProvider);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapRazorPages();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();