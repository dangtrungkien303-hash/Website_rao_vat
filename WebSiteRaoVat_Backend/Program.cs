using Microsoft.EntityFrameworkCore;
using WebSiteRaoVat_Backend.Data;

var builder = WebApplication.CreateBuilder(args);

// ??ng ký Database (Ch? khai báo 1 l?n duy nh?t ? ?ây)
builder.Services.AddDbContext<WebSiteRaoVatContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // Giúp hi?n th? ?nh t? wwwroot

app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run(); ftffy