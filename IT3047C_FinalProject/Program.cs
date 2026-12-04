using IT3047C_FinalProject.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// MVC
// (Nullable reference types are on, so turn off the automatic "[Required]" they would add
// to every non-nullable property of a model. Required fields are marked explicitly instead.)
builder.Services.AddControllersWithViews(options =>
{
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
});

// Register the DbContext with the DI container. The connection string comes from
// appsettings.json, and the context is then injected into the controllers.
builder.Services.AddDbContext<GameReviewContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("GameReviewContext")));

var app = builder.Build();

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

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
