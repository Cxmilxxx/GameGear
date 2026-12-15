namespace GameGear.Web.Routes
{
    public static class RutasConfig
    {
        public static void MapearRutas(this WebApplication app)
        {
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Catalogo}/{action=Index}/{id?}");
        }
    }
}
