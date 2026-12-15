using GameGear.Core;
using GameGear.Core.Services;
using Xunit;

namespace GameGear.Tests
{
    public class GestorCalificacionesTests
    {
        private static Usuario Ana() { return new Usuario(1, "Ana", "ana@correo.com", "123456", RolUsuario.Cliente); }
        private static Usuario Luis() { return new Usuario(2, "Luis", "luis@correo.com", "123456", RolUsuario.Cliente); }

        [Fact]
        public void Calificar_PrimeraVez_DevuelveGracias()
        {
            GestorCalificaciones gestor = new GestorCalificaciones();

            string resultado = gestor.Calificar(Ana(), 1, 5, "Excelente");

            Assert.Equal("¡Gracias por calificar este producto!", resultado);
        }

        [Fact]
        public void Calificar_ConPuntajeInvalido_DevuelveErrorYNoGuarda()
        {
            GestorCalificaciones gestor = new GestorCalificaciones();

            string resultado = gestor.Calificar(Ana(), 1, 6, "Excelente");

            Assert.StartsWith("Error:", resultado);
            Assert.Null(gestor.ObtenerDeUsuario(1, 1));
        }

        [Fact]
        public void Calificar_DosVecesElMismoProducto_ActualizaLaExistente()
        {
            GestorCalificaciones gestor = new GestorCalificaciones();
            gestor.Calificar(Ana(), 1, 2, "Regular");

            string resultado = gestor.Calificar(Ana(), 1, 5, "  Cambié de opinión  ");

            Assert.Equal("Tu calificación fue actualizada.", resultado);
            Assert.Equal(1, gestor.ObtenerResumen(1).Total);
            Assert.Equal(5, gestor.ObtenerDeUsuario(1, 1).Puntaje);
            Assert.Equal("Cambié de opinión", gestor.ObtenerDeUsuario(1, 1).Comentario);
        }

        [Fact]
        public void ObtenerResumen_ConVariasCalificaciones_CalculaElPromedio()
        {
            GestorCalificaciones gestor = new GestorCalificaciones();
            gestor.Calificar(Ana(), 1, 5, "");
            gestor.Calificar(Luis(), 1, 3, "");

            ResumenCalificacion resumen = gestor.ObtenerResumen(1);

            Assert.Equal(2, resumen.Total);
            Assert.Equal(4.0, resumen.Promedio, 2);
        }

        [Fact]
        public void ObtenerResumen_ProductoSinCalificaciones_DevuelveTotalCero()
        {
            ResumenCalificacion resumen = new GestorCalificaciones().ObtenerResumen(99);

            Assert.Equal(0, resumen.Total);
            Assert.Equal(0.0, resumen.Promedio, 2);
        }

        [Fact]
        public void ObtenerPorProducto_DevuelveSoloLasDeEseProducto()
        {
            GestorCalificaciones gestor = new GestorCalificaciones();
            gestor.Calificar(Ana(), 1, 5, "A");
            gestor.Calificar(Ana(), 2, 4, "B");

            Assert.Single(gestor.ObtenerPorProducto(1));
            Assert.Empty(gestor.ObtenerPorProducto(3));
        }

        [Fact]
        public void ObtenerPorProducto_NuncaDevuelveMasDeVeinte()
        {
            GestorCalificaciones gestor = new GestorCalificaciones();
            for (int i = 1; i <= 25; i++)
            {
                gestor.Calificar(new Usuario(i, "U" + i, "u" + i + "@c.com", "123456", RolUsuario.Cliente), 1, 4, "");
            }

            Assert.Equal(20, gestor.ObtenerPorProducto(1).Count);
        }

        [Fact]
        public void ObtenerResumenes_AgrupaPorProducto()
        {
            GestorCalificaciones gestor = new GestorCalificaciones();
            gestor.Calificar(Ana(), 1, 5, "");
            gestor.Calificar(Ana(), 2, 3, "");

            Assert.Equal(2, gestor.ObtenerResumenes().Count);
        }
    }
}
