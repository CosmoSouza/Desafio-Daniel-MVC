using DesafioDaniel.Repositorio; // IMPORTANTE

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// ?? Adiciona o repositório na DI
builder.Services.AddSingleton<IContatoRepositorio, ContatoRepositorio>();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
