using Microsoft.EntityFrameworkCore; // <-- Necesario para UseSqlServer
using MVC_EF.Data;

var builder = WebApplication.CreateBuilder(args);

// Registrar DbCons para que UsuarioController pueda usarlo
builder.Services.AddDbContext<DbCons>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("conexion")));

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
