using System.Collections.Generic;
using System.Linq;
using GameGear.Core;
using GameGear.Core.Busqueda;
using Xunit;

namespace GameGear.Tests.Busqueda
{
    public class BuscadorProductosTests
    {
        private static List<Producto> Catalogo()
        {
            return new List<Producto>
            {
                new Producto(1, "Mouse Gamer RGB", "Perifericos", 79.90m, 10) { Marca = "Logitech" },
                new Producto(2, "Teclado Mecánico TKL", "Perifericos", 189.90m, 10) { Marca = "Redragon" },
                new Producto(3, "Audifonos 7.1", "Perifericos", 129.90m, 10) { Marca = "HyperX" }
            };
        }

        [Theory]
        [InlineData("Teclado Mecánico", "teclado mecanico")]
        [InlineData("  MOUSE  ", "mouse")]
        [InlineData(null, "")]
        [InlineData("   ", "")]
        public void Simplificar_QuitaTildesMayusculasYEspacios(string texto, string esperado)
        {
            Assert.Equal(esperado, BuscadorProductos.Simplificar(texto));
        }

        [Fact]
        public void Filtrar_ConConsultaVacia_DevuelveTodosLosProductos()
        {
            Assert.Equal(3, BuscadorProductos.Filtrar(Catalogo(), "").Count);
        }

        [Fact]
        public void Filtrar_IgnoraTildesYMayusculas()
        {
            List<Producto> resultado = BuscadorProductos.Filtrar(Catalogo(), "MECANICO");

            Assert.Equal(2, resultado[0].Id);
            Assert.Single(resultado);
        }

        [Fact]
        public void Filtrar_ConPlural_EncuentraElProductoEnModoRelajado()
        {
            List<Producto> resultado = BuscadorProductos.Filtrar(Catalogo(), "mouses");

            Assert.Equal(1, resultado.Single().Id);
        }

        [Fact]
        public void Filtrar_ConSinonimo_EncuentraElProducto()
        {
            // "headset" es sinónimo de "audifonos"
            List<Producto> resultado = BuscadorProductos.Filtrar(Catalogo(), "headset");

            Assert.Equal(3, resultado.Single().Id);
        }

        [Fact]
        public void Filtrar_ConEscrituraFonetica_EncuentraMouse()
        {
            // "maus" suena como "mouse" ("ou" se trata como "au")
            Assert.Equal(1, BuscadorProductos.Filtrar(Catalogo(), "maus").Single().Id);
        }

        [Fact]
        public void Filtrar_SinCoincidencias_DevuelveListaVacia()
        {
            Assert.Empty(BuscadorProductos.Filtrar(Catalogo(), "impresora"));
        }

        [Fact]
        public void Coincide_ConConsultaSoloDeEspacios_DevuelveFalse()
        {
            Assert.False(BuscadorProductos.Coincide("Mouse Gamer", "   ", false));
        }

        [Fact]
        public void Sugerir_ConMenosDeDosLetras_NoDevuelveSugerencias()
        {
            Assert.Empty(BuscadorProductos.Sugerir(Catalogo(), "m", 6));
        }

        [Fact]
        public void Sugerir_ConConsultaValida_IncluyeProductoCategoriaYMarca()
        {
            List<Sugerencia> sugerencias = BuscadorProductos.Sugerir(Catalogo(), "peri", 6);
            Assert.Contains(sugerencias, s => s.Tipo == "Categoria");

            List<Sugerencia> porMarca = BuscadorProductos.Sugerir(Catalogo(), "logi", 6);
            Assert.Contains(porMarca, s => s.Tipo == "Marca" && s.Valor == "Logitech");

            List<Sugerencia> porProducto = BuscadorProductos.Sugerir(Catalogo(), "mouse", 6);
            Assert.Contains(porProducto, s => s.Tipo == "Producto" && s.ProductoId == 1);
        }

        [Fact]
        public void Sugerir_NuncaSuperaElMaximoPedido()
        {
            Assert.InRange(BuscadorProductos.Sugerir(Catalogo(), "gam", 3).Count, 0, 3);
        }
    }
}
