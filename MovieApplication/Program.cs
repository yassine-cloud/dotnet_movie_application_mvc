using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MovieApplication.Data;
using MovieApplication.Services.Services;
using MovieApplication.Repositories.Interfaces;
using MovieApplication.Repositories;
using MovieApplication.Services.Interfaces;
using MovieApplication.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<MovieApplicationContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("MovieApplicationDatabase"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("MovieApplicationDatabase"))
    ));

// Register the AuditLogInterceptor as scoped (one per request)
builder.Services.AddScoped<AuditLogInterceptor>();

// ===== REPOSITORY PATTERN REGISTRATION =====

// Register Generic Repository
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

// Register Specific Repositories
builder.Services.AddScoped<IMovieRepository, MovieRepository>();
builder.Services.AddScoped<IGenreRepository, GenreRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();

// Register Unit of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Register Services that use Repository Pattern
builder.Services.AddScoped<IMovieServiceRepository, MovieServiceRepository>();

// ===== EXISTING SERVICES ===== */

// Register the MovieService (LINQ)
builder.Services.AddScoped<IMovieService, ServiceMovie>();

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// 🔥 Auto-sync the database on startup 
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MovieApplicationContext>();
    db.Database.Migrate();  // applies migrations automatically (will work with migrations)
    
    // Seed movies from JSON if the Movie table is empty
    MovieApplicationContext.SeedMoviesFromJsonIfEmpty(db);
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

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
    );

app.Run();
