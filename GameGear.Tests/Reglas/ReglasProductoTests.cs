using System.Collections.Generic;
using GameGear.Core;
using GameGear.Core.Reglas;
using Xunit;

namespace GameGear.Tests.Reglas
{
    public class ReglasProductoTests
    {
        private static string Validar(string nombre = "Mouse Gamer", string marca = "Logitech", string categoria = "Perifericos",
                                      string descripcion = "Un mouse", decimal precio = 79.90m, int stock = 10,
                                      int stockMinimo = 5, string imagenUrl = "https://sitio.com/mouse.png")
        {
            return ReglasProducto.Validar(nombre, marca, categoria, descripcion, precio, stock, stockMinimo, imagenUrl);
        }

        [Fact]
        public void Validar_ConProductoCorrecto_DevuelveNull()
        {
            Assert.Null(Validar());
        }

        [Theory]
        [InlineData("", "Perifericos")]
        [InlineData("Mouse", "")]
        [InlineData(null, "Perifericos")]
        public void Validar_SinNombreOCategoria_DevuelveObligatorios(string nombre, string categoria)
        {
            Assert.Equal("Error: el nombre y la categoría son obligatorios.", Validar(nombre: nombre, categoria: categoria));
        }

        [Fact]
        public void Validar_ConNombreDe151Caracteres_DevuelveError()
        {
            Assert.Equal("Error: el nombre no puede superar los 150 caracteres.", Validar(nombre: new string('a', 151)));
        }

        [Fact]
        public void Validar_ConNombreDe150Caracteres_EsValido()
        {
            Assert.Null(Validar(nombre: new string('a', 150)));
        }

        [Fact]
        public void Validar_ConCategoriaDe51Caracteres_DevuelveError()
        {
            Assert.Equal("Error: la categoría no puede superar los 50 caracteres.", Validar(categoria: new string('a', 51)));
        }

        [Fact]
        public void Validar_ConMarcaDe51Caracteres_DevuelveError()
        {
            Assert.Equal("Error: la marca no puede superar los 50 caracteres.", Validar(marca: new string('a', 51)));
        }

        [Fact]
        public void Validar_ConDescripcionDe1001Caracteres_DevuelveError()
        {
            Assert.Equal("Error: la descripción no puede superar los 1000 caracteres.", Validar(descripcion: new string('a', 1001)));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-10)]
        public void Validar_ConPrecioNoPositivo_DevuelveError(int precio)
        {
            Assert.Equal("Error: el precio debe ser mayor a 0.", Validar(precio: precio));
        }

        [Fact]
        public void Validar_ConPrecioMinimoValido_EsValido()
        {
            // Valor límite: 0.01 es lo menor permitido
            Assert.Null(Validar(precio: 0.01m));
        }

        [Fact]
        public void Validar_ConPrecioExcesivo_DevuelveError()
        {
            Assert.Equal("Error: el precio es demasiado alto.", Validar(precio: 100000000m));
        }

        [Fact]
        public void Validar_ConTresDecimales_DevuelveError()
        {
            Assert.Equal("Error: el precio admite como máximo 2 decimales.", Validar(precio: 10.999m));
        }

        [Fact]
        public void Validar_ConStockNegativo_DevuelveError()
        {
            Assert.Equal("Error: el stock no puede ser negativo.", Validar(stock: -1));
        }

        [Fact]
        public void Validar_ConStockCero_EsValido()
        {
            Assert.Null(Validar(stock: 0));
        }

        [Fact]
        public void Validar_ConStockMinimoNegativo_DevuelveError()
        {
            Assert.Equal("Error: el stock mínimo no puede ser negativo.", Validar(stockMinimo: -1));
        }

        [Theory]
        [InlineData("ftp://sitio.com/a.png")]
        [InlineData("no-es-una-url")]
        public void Validar_ConUrlDeImagenInvalida_DevuelveError(string url)
        {
            Assert.Equal("Error: la URL de la imagen no es válida (debe empezar con http:// o https://).",
                Validar(imagenUrl: url));
        }

        [Fact]
        public void Validar_ConImagenLocal_EsValido()
        {
            Assert.Null(Validar(imagenUrl: "/images/productos/mouse-gamer-rgb.svg"));
        }

        [Fact]
        public void Validar_SinUrlDeImagen_EsValido()
        {
            Assert.Null(Validar(imagenUrl: ""));
        }

        // ---------- Ajuste de stock ----------

        [Theory]
        [InlineData(1)]
        [InlineData(-1)]
        [InlineData(10000)]    // límite superior
        [InlineData(-10000)]
        public void ValidarAjusteStock_ConAjusteValido_DevuelveNull(int ajuste)
        {
            Assert.Null(ReglasProducto.ValidarAjusteStock(ajuste));
        }

        [Fact]
        public void ValidarAjusteStock_ConCero_DevuelveError()
        {
            Assert.Equal("Error: el ajuste de stock no puede ser 0.", ReglasProducto.ValidarAjusteStock(0));
        }

        [Theory]
        [InlineData(10001)]
        [InlineData(-10001)]
        public void ValidarAjusteStock_SobreElMaximo_DevuelveError(int ajuste)
        {
            Assert.Equal("Error: el ajuste máximo por operación es de 10000 unidades.", ReglasProducto.ValidarAjusteStock(ajuste));
        }

        // ---------- Ficha técnica ----------

        [Fact]
        public void ParsearAtributos_ConTextoVacio_DevuelveListaVacia()
        {
            string error = ReglasProducto.ParsearAtributos("   ", out List<AtributoProducto> atributos);

            Assert.Null(error);
            Assert.Empty(atributos);
        }

        [Fact]
        public void ParsearAtributos_ConLineasValidas_CreaUnAtributoPorLinea()
        {
            string error = ReglasProducto.ParsearAtributos("DPI: 12000\r\nConexión: USB", out List<AtributoProducto> atributos);

            Assert.Null(error);
            Assert.Equal(2, atributos.Count);
            Assert.Equal("DPI", atributos[0].Nombre);
            Assert.Equal("12000", atributos[0].Valor);
        }

        [Theory]
        [InlineData("sin dos puntos")]
        [InlineData(": valor sin nombre")]
        [InlineData("Nombre:")]
        public void ParsearAtributos_ConFormatoIncorrecto_DevuelveError(string texto)
        {
            string error = ReglasProducto.ParsearAtributos(texto, out List<AtributoProducto> atributos);

            Assert.StartsWith("Error: la línea", error);
        }

        [Fact]
        public void ParsearAtributos_ConAtributoRepetido_DevuelveError()
        {
            string error = ReglasProducto.ParsearAtributos("DPI: 1\nDpi: 2", out List<AtributoProducto> atributos);

            Assert.Equal("Error: el atributo 'Dpi' está repetido en la ficha técnica.", error);
        }

        [Fact]
        public void ParsearAtributos_ConMasDe20Atributos_DevuelveError()
        {
            string texto = string.Join("\n", System.Linq.Enumerable.Range(1, 21).Select(i => $"Attr{i}: v"));

            string error = ReglasProducto.ParsearAtributos(texto, out List<AtributoProducto> atributos);

            Assert.Equal("Error: la ficha técnica admite como máximo 20 atributos.", error);
        }

        [Fact]
        public void ParsearAtributos_ConNombreMuyLargo_DevuelveError()
        {
            string error = ReglasProducto.ParsearAtributos(new string('a', 51) + ": valor", out List<AtributoProducto> atributos);

            Assert.StartsWith("Error: en la ficha técnica", error);
        }

        [Fact]
        public void AtributosATexto_ConAtributos_UneUnaLineaPorAtributo()
        {
            List<AtributoProducto> atributos = new List<AtributoProducto>
            {
                new AtributoProducto("DPI", "12000"),
                new AtributoProducto("Conexión", "USB")
            };

            string texto = ReglasProducto.AtributosATexto(atributos);

            Assert.Equal("DPI: 12000" + System.Environment.NewLine + "Conexión: USB", texto);
        }

        [Fact]
        public void AtributosATexto_ConListaNula_DevuelveTextoVacio()
        {
            Assert.Equal("", ReglasProducto.AtributosATexto(null));
        }
    }
}
