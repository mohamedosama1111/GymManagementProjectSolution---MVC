using GymManagementProject___MVC.Contexts;
using GymManagementProject___MVC.Repositories.Classes;
using GymManagementProject___MVC.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//register service in DI Container
builder.Services.AddDbContext<GymDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddScoped<IPlanRepository, PlanRepository>();
builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();

/*
    1] AddSingleton
    --> Ask CLR to create one instance per application
    --> All requests share the same instance

    2] AddScoped
    --> Ask CLR to create one instance per HTTP request
    --> Services within the same request share the same instance

    3] AddTransient
    --> Ask CLR to create new instance every time it is requested
*/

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
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();