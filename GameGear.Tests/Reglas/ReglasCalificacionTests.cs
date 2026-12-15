using GameGear.Core.Reglas;
using Xunit;

namespace GameGear.Tests.Reglas
{
    public class ReglasCalificacionTests
    {
        [Theory]
        [InlineData(1)]   // límite inferior
        [InlineData(3)]
        [InlineData(5)]   // límite superior
        public void Validar_ConPuntajeEnRango_DevuelveNull(int puntaje)
        {
            Assert.Null(ReglasCalificacion.Validar(puntaje, "Muy bueno"));
        }

        [Theory]
        [InlineData(0)]   // justo debajo
        [InlineData(6)]   // justo encima
        [InlineData(-3)]
        public void Validar_ConPuntajeFueraDeRango_DevuelveError(int puntaje)
        {
            Assert.Equal("Error: la calificación debe ser de 1 a 5 estrellas.",
                ReglasCalificacion.Validar(puntaje, "Comentario"));
        }

        [Fact]
        public void Validar_ConComentarioNulo_EsValido()
        {
            Assert.Null(ReglasCalificacion.Validar(4, null));
        }

        [Fact]
        public void Validar_ConComentarioDe500Caracteres_EsValido()
        {
            // Valor límite exacto
            Assert.Null(ReglasCalificacion.Validar(4, new string('a', 500)));
        }

        [Fact]
        public void Validar_ConComentarioDe501Caracteres_DevuelveError()
        {
            Assert.Equal("Error: el comentario no puede superar los 500 caracteres.",
                ReglasCalificacion.Validar(4, new string('a', 501)));
        }
    }
}
