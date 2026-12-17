using GameGear.Core.Data;
using GameGear.Core.Interfaces;
using GameGear.Core.Services;
using GameGear.Core.Services.Sql;
using GameGear.Web.Routes;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// El filtro de antifalsificación exige un token en cada formulario POST (los formularios
// con asp-action lo incluyen solos). Evita que otra página envíe acciones a nombre del usuario.
builder.Services.AddControllersWithViews(opciones =>
{
    opciones.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});
builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Interruptor en appsettings.json:
//   "UsarBaseDeDatos": true   -> los datos se guardan en SQL Server
//   "UsarBaseDeDatos": false  -> los datos viven en memoria (se pierden al cerrar)
// Gracias a las interfaces, los controladores y las vistas no se enteran del cambio.
bool usarBaseDeDatos = builder.Configuration.GetValue<bool>("UsarBaseDeDatos");

if (usarBaseDeDatos)
{
    string cadenaConexion = builder.Configuration.GetConnectionString("GameGear");
    ConexionBD conexionBD = new ConexionBD(cadenaConexion);

    // Antes de usar SQL Server se comprueba que responde. Si no (servidor apagado,
    // instancia mal escrita, script de la base sin ejecutar...), la web NO se cae con
    // "SqlException ... error: 26": avisa en la consola y trabaja con datos en memoria.
    if (!conexionBD.PuedeConectar(out string motivo))
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("[GameGear] No se pudo conectar a SQL Server. Se usarán datos EN MEMORIA.");
        Console.WriteLine("[GameGear] Motivo: " + motivo);
        Console.WriteLine("[GameGear] Para usar la base: inicia SQL Server, ejecuta Database/GameGear.sql y revisa ConnectionStrings:GameGear.");
        Console.ResetColor();

        usarBaseDeDatos = false;
    }
}

if (usarBaseDeDatos)
{
    string cadenaConexion = builder.Configuration.GetConnectionString("GameGear");

    builder.Services.AddSingleton(new ConexionBD(cadenaConexion));
    builder.Services.AddSingleton<IGestorUsuarios, GestorUsuariosSql>();
    builder.Services.AddSingleton<IGestorProductos, GestorProductosSql>();
    builder.Services.AddSingleton<IGestorPedidos, GestorPedidosSql>();
    builder.Services.AddSingleton<IGestorCalificaciones, GestorCalificacionesSql>();
}
else
{
    builder.Services.AddSingleton<IGestorUsuarios, GestorUsuarios>();
    builder.Services.AddSingleton<IGestorProductos, GestorProductos>();
    builder.Services.AddSingleton<IGestorPedidos, GestorPedidos>();
    builder.Services.AddSingleton<IGestorCalificaciones, GestorCalificaciones>();
}

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler(error => error.Run(async contexto =>
    {
        contexto.Response.ContentType = "text/plain; charset=utf-8";
        await contexto.Response.WriteAsync("Ocurrió un error. Vuelve a la página anterior e inténtalo de nuevo.");
    }));
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapearRutas();

app.Run();
