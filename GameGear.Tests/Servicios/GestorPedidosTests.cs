using GameGear.Core;
using GameGear.Core.Services;
using Xunit;

namespace GameGear.Tests
{
    public class GestorPedidosTests
    {
        private static Usuario CrearUsuario(int id = 1)
        {
            return new Usuario(id, "Cliente Prueba", "cliente@gamegear.com", "123456", RolUsuario.Cliente);
        }

        private static Carrito CrearCarrito(Usuario usuario, Producto producto, int cantidad)
        {
            Carrito carrito = new Carrito(usuario);
            carrito.Items.Add(new ItemCarrito(producto, cantidad));
            return carrito;
        }

        [Fact]
        public void ProcesarCompra_ConDatosValidos_DevuelveCompraConfirmada()
        {
            // Arrange
            GestorPedidos gestor = new GestorPedidos();
            Usuario usuario = new Usuario(1, "Cliente Prueba", "cliente@gamegear.com", "123456", RolUsuario.Cliente);
            Producto producto = new Producto(1, "Mouse Gamer RGB", "Perifericos", 79.90m, 10);
            Carrito carrito = new Carrito(usuario);
            carrito.Items.Add(new ItemCarrito(producto, 2));

            // Act
            string resultado = gestor.ProcesarCompra(usuario, carrito, MedioPago.Tarjeta, TipoEntrega.RecojoEnTienda, out Pedido pedidoGenerado);

            // Assert
            Assert.Equal($"Compra confirmada: se generó el pedido #{pedidoGenerado.Id}.", resultado);
        }

        [Fact]
        public void ProcesarCompra_ConDatosValidos_DescuentaElStock()
        {
            GestorPedidos gestor = new GestorPedidos();
            Usuario usuario = CrearUsuario();
            Producto producto = new Producto(1, "Mouse", "Perifericos", 80m, 10);

            gestor.ProcesarCompra(usuario, CrearCarrito(usuario, producto, 3), MedioPago.Tarjeta, TipoEntrega.Delivery, out Pedido pedido);

            Assert.Equal(7, producto.Stock);
        }

        [Fact]
        public void ProcesarCompra_EnLaPrimeraCompra_AplicaElDescuentoDeBienvenida()
        {
            GestorPedidos gestor = new GestorPedidos();
            Usuario usuario = CrearUsuario();
            Producto producto = new Producto(1, "Mouse", "Perifericos", 100m, 10);

            gestor.ProcesarCompra(usuario, CrearCarrito(usuario, producto, 2), MedioPago.Tarjeta, TipoEntrega.Delivery, out Pedido pedido);

            Assert.Equal(25m, pedido.Descuento);
            Assert.Equal(175m, pedido.Total);   // 200 - 25
            Assert.Equal(200m, pedido.Subtotal());
        }

        [Fact]
        public void ProcesarCompra_EnLaSegundaCompra_NoAplicaDescuento()
        {
            GestorPedidos gestor = new GestorPedidos();
            Usuario usuario = CrearUsuario();
            Producto producto = new Producto(1, "Mouse", "Perifericos", 100m, 10);
            gestor.ProcesarCompra(usuario, CrearCarrito(usuario, producto, 1), MedioPago.Tarjeta, TipoEntrega.Delivery, out Pedido primero);

            gestor.ProcesarCompra(usuario, CrearCarrito(usuario, producto, 1), MedioPago.Tarjeta, TipoEntrega.Delivery, out Pedido segundo);

            Assert.Equal(0m, segundo.Descuento);
            Assert.Equal(100m, segundo.Total);
        }

        [Fact]
        public void ProcesarCompra_ConCarritoVacio_DevuelveErrorYNoGeneraPedido()
        {
            GestorPedidos gestor = new GestorPedidos();
            Usuario usuario = CrearUsuario();

            string resultado = gestor.ProcesarCompra(usuario, new Carrito(usuario), MedioPago.Tarjeta, TipoEntrega.Delivery, out Pedido pedido);

            Assert.Equal("Error: el carrito está vacío.", resultado);
            Assert.Null(pedido);
        }

        [Fact]
        public void ProcesarCompra_ConStockInsuficiente_NoModificaElStock()
        {
            GestorPedidos gestor = new GestorPedidos();
            Usuario usuario = CrearUsuario();
            Producto producto = new Producto(1, "Mouse", "Perifericos", 80m, 1);

            string resultado = gestor.ProcesarCompra(usuario, CrearCarrito(usuario, producto, 2), MedioPago.Tarjeta, TipoEntrega.Delivery, out Pedido pedido);

            Assert.Equal("Error: stock insuficiente para 'Mouse'.", resultado);
            Assert.Equal(1, producto.Stock);
        }

        [Fact]
        public void ValidarCantidad_ConCantidadFueraDeRango_DevuelveError()
        {
            GestorPedidos gestor = new GestorPedidos();

            Assert.NotNull(gestor.ValidarCantidad(0));
            Assert.NotNull(gestor.ValidarCantidad(11));
            Assert.Null(gestor.ValidarCantidad(10));
        }

        [Fact]
        public void ObtenerHistorial_DevuelveSoloLosPedidosDelUsuario()
        {
            GestorPedidos gestor = new GestorPedidos();
            Usuario ana = CrearUsuario(1);
            Usuario luis = CrearUsuario(2);
            Producto producto = new Producto(1, "Mouse", "Perifericos", 80m, 50);
            gestor.ProcesarCompra(ana, CrearCarrito(ana, producto, 1), MedioPago.Tarjeta, TipoEntrega.Delivery, out Pedido p1);
            gestor.ProcesarCompra(luis, CrearCarrito(luis, producto, 1), MedioPago.Tarjeta, TipoEntrega.Delivery, out Pedido p2);

            Assert.Single(gestor.ObtenerHistorial(1));
            Assert.Empty(gestor.ObtenerHistorial(99));
        }

        [Fact]
        public void EsPrimeraCompra_AntesYDespuesDeComprar_CambiaDeVerdaderoAFalso()
        {
            GestorPedidos gestor = new GestorPedidos();
            Usuario usuario = CrearUsuario();
            Producto producto = new Producto(1, "Mouse", "Perifericos", 80m, 10);

            bool antes = gestor.EsPrimeraCompra(usuario.Id);
            gestor.ProcesarCompra(usuario, CrearCarrito(usuario, producto, 1), MedioPago.Tarjeta, TipoEntrega.Delivery, out Pedido pedido);
            bool despues = gestor.EsPrimeraCompra(usuario.Id);

            Assert.True(antes);
            Assert.False(despues);
        }
    }
}
