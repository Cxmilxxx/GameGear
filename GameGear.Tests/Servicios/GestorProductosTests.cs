using System.Collections.Generic;
using System.Linq;
using GameGear.Core;
using GameGear.Core.Services;
using Xunit;

namespace GameGear.Tests
{
    public class GestorProductosTests
    {
        private static Producto ProductoNuevo(string nombre = "Mouse Nuevo", decimal precio = 50m, int stock = 10)
        {
            return new Producto(0, nombre, "Perifericos", precio, stock) { Marca = "Marca" };
        }

        [Fact]
        public void ObtenerTodos_DevuelveElCatalogoInicialSoloConActivos()
        {
            GestorProductos gestor = new GestorProductos();

            List<Producto> productos = gestor.ObtenerTodos();

            Assert.NotEmpty(productos);
            Assert.True(productos.All(p => p.Activo));
        }

        [Fact]
        public void ObtenerPorId_ConIdExistente_DevuelveElProducto()
        {
            Assert.Equal("Mouse Gamer RGB", new GestorProductos().ObtenerPorId(1).Nombre);
        }

        [Fact]
        public void ObtenerPorId_ConIdInexistente_DevuelveNull()
        {
            Assert.Null(new GestorProductos().ObtenerPorId(9999));
        }

        [Fact]
        public void ObtenerCategorias_DevuelveCategoriasSinRepetirYOrdenadas()
        {
            List<string> categorias = new GestorProductos().ObtenerCategorias();

            Assert.Equal(categorias.Distinct().Count(), categorias.Count);
            Assert.Equal(categorias.OrderBy(c => c).ToList(), categorias);
        }

        [Fact]
        public void ObtenerMarcas_NoIncluyeMarcasVacias()
        {
            Assert.True(new GestorProductos().ObtenerMarcas().All(m => m != ""));
        }

        [Fact]
        public void Crear_ConDatosValidos_AsignaIdYLoAgregaAlCatalogo()
        {
            GestorProductos gestor = new GestorProductos();
            Producto nuevo = ProductoNuevo("  Mouse Nuevo  ");

            string resultado = gestor.Crear(nuevo);

            Assert.Equal("Producto creado correctamente.", resultado);
            Assert.True(nuevo.Id > 52);
            Assert.Equal("Mouse Nuevo", gestor.ObtenerPorId(nuevo.Id).Nombre);   // se normaliza (sin espacios)
        }

        [Fact]
        public void Crear_ConPrecioInvalido_DevuelveErrorYNoLoAgrega()
        {
            GestorProductos gestor = new GestorProductos();
            int antes = gestor.ObtenerTodosAdmin().Count;

            string resultado = gestor.Crear(ProductoNuevo(precio: 0m));

            Assert.Equal("Error: el precio debe ser mayor a 0.", resultado);
            Assert.Equal(antes, gestor.ObtenerTodosAdmin().Count);
        }

        [Fact]
        public void Actualizar_ConDatosValidos_ModificaElProducto()
        {
            GestorProductos gestor = new GestorProductos();
            Producto cambios = ProductoNuevo("Mouse Renovado", 99m);
            cambios.Id = 1;

            string resultado = gestor.Actualizar(cambios);

            Assert.Equal("Producto actualizado correctamente.", resultado);
            Assert.Equal(99m, gestor.ObtenerPorId(1).Precio);
        }

        [Fact]
        public void Actualizar_ConProductoInexistente_DevuelveError()
        {
            Producto cambios = ProductoNuevo();
            cambios.Id = 9999;

            Assert.Equal("Error: el producto no existe.", new GestorProductos().Actualizar(cambios));
        }

        [Fact]
        public void Actualizar_ConDatosInvalidos_DevuelveErrorYNoCambiaNada()
        {
            GestorProductos gestor = new GestorProductos();
            Producto cambios = ProductoNuevo("", 99m);
            cambios.Id = 1;

            string resultado = gestor.Actualizar(cambios);

            Assert.StartsWith("Error:", resultado);
            Assert.Equal("Mouse Gamer RGB", gestor.ObtenerPorId(1).Nombre);
        }

        [Fact]
        public void Actualizar_DesactivandoElProducto_LoOcultaDeLaTienda()
        {
            GestorProductos gestor = new GestorProductos();
            Producto cambios = ProductoNuevo("Mouse Gamer RGB", 79.90m);
            cambios.Id = 1;
            cambios.Activo = false;

            gestor.Actualizar(cambios);

            Assert.DoesNotContain(1, gestor.ObtenerTodos().Select(p => p.Id));
            Assert.NotNull(gestor.ObtenerPorId(1));   // sigue existiendo (puede tener pedidos)
        }

        [Fact]
        public void AjustarStock_ConReposicion_SumaUnidades()
        {
            GestorProductos gestor = new GestorProductos();
            int antes = gestor.ObtenerPorId(1).Stock;

            string resultado = gestor.AjustarStock(1, 5);

            Assert.Equal($"Stock actualizado: {antes + 5} unidades disponibles.", resultado);
        }

        [Fact]
        public void AjustarStock_ConDescuento_RestaUnidades()
        {
            GestorProductos gestor = new GestorProductos();
            int antes = gestor.ObtenerPorId(1).Stock;

            gestor.AjustarStock(1, -5);

            Assert.Equal(antes - 5, gestor.ObtenerPorId(1).Stock);
        }

        [Fact]
        public void AjustarStock_QueDejaStockNegativo_DevuelveError()
        {
            GestorProductos gestor = new GestorProductos();
            int stock = gestor.ObtenerPorId(1).Stock;

            string resultado = gestor.AjustarStock(1, -(stock + 1));

            Assert.StartsWith("Error: el stock no puede quedar negativo", resultado);
        }

        [Fact]
        public void AjustarStock_DejandoStockEnCero_EsValido()
        {
            GestorProductos gestor = new GestorProductos();
            int stock = gestor.ObtenerPorId(1).Stock;

            gestor.AjustarStock(1, -stock);

            Assert.Equal(0, gestor.ObtenerPorId(1).Stock);
        }

        [Fact]
        public void AjustarStock_ConCero_DevuelveError()
        {
            Assert.Equal("Error: el ajuste de stock no puede ser 0.", new GestorProductos().AjustarStock(1, 0));
        }

        [Fact]
        public void AjustarStock_ConProductoInexistente_DevuelveError()
        {
            Assert.Equal("Error: el producto no existe.", new GestorProductos().AjustarStock(9999, 5));
        }

        [Fact]
        public void ObtenerStockBajo_DevuelveSoloActivosConStockMenorOIgualAlMinimo()
        {
            List<Producto> bajos = new GestorProductos().ObtenerStockBajo();

            Assert.NotEmpty(bajos);
            Assert.True(bajos.All(p => p.Activo && p.Stock <= p.StockMinimo));
        }
    }
}
