using Microsoft.EntityFrameworkCore;
using PermisosTrabajo.Data;
using PermisosTrabajo.Services;
using PermisosTrabajo.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// Add DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register Services
builder.Services.AddScoped<IObraService, ObraService>();
builder.Services.AddScoped<IContratistaService, ContratistaService>();
builder.Services.AddScoped<ILugarTrabajoService, LugarTrabajoService>();
builder.Services.AddScoped<ISupervisorService, SupervisorService>();
builder.Services.AddScoped<IGralTipoTrabajoService, GralTipoTrabajoService>();
builder.Services.AddScoped<IGralEquipoEstadoService, GralEquipoEstadoService>();
builder.Services.AddScoped<IGralEquipoCondicionEntregaService, GralEquipoCondicionEntregaService>();
builder.Services.AddScoped<ITareaService, TareaService>();
builder.Services.AddScoped<IPermisoTrabajoService, PermisoTrabajoService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
