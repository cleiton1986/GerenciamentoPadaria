
using AspNetCoreHero.ToastNotification;
using GerenciamentoPadaria.AppService;
using GerenciamentoPadaria.AppService.Views;
using GerenciamentoPadaria.DataACess;
using GerenciamentoPadaria.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("DdConexao");

builder.Services.AddMemoryCache();

builder.Services.AddDbContext<Contexto>(opc => 
             opc.UseSqlServer(connectionString));

builder.Services.AddScoped<IClienteRepositoy, ClienteRepositoy>();
builder.Services.AddScoped<IClienteAppService, ClienteAppService>();
builder.Services.AddScoped<IProdutoAppService, ProdutoAppService>();
builder.Services.AddScoped<IProdutoRepositoy, ProdutoRepositoy>();




var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Cliente}/{action=Index}")
    .WithStaticAssets();




app.Run();
