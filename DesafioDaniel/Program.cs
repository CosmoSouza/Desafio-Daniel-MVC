using DesafioDaniel.Data;
using DesafioDaniel.Repositorio;
using Microsoft.EntityFrameworkCore; // IMPORTANTE

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<BancoContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("BancoContext")));

// MVC
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<IContatoRepositorio, ContatoRepositorio>();


var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
