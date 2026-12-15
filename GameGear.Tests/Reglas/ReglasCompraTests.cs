using GameGear.Core;
using GameGear.Core.Reglas;
using Xunit;

namespace GameGear.Tests.Reglas
{
    // Partición de equivalencia + valores límite de la cantidad, descuento de
    // primera compra y tabla de decisión de la compra.
    public class ReglasCompraTests
    {
        private static Usuario CrearUsuario()
        {
            return new Usuario(1, "Cliente Prueba", "cliente@gamegear.com", "abcdef", RolUsuario.Cliente);
        }

        private static Carrito CrearCarritoCon(Producto producto, int cantidad)
        {
            Carrito carrito = new Carrito(CrearUsuario());
            carrito.Items.Add(new ItemCarrito(producto, cantidad));
            return carrito;
        }

        // ---------- Cantidad: valores límite (0, 1, 10, 11) ----------

        [Theory]
        [InlineData(1)]    // límite inferior válido
        [InlineData(5)]    // valor intermedio
        [InlineData(10)]   // límite superior válido
        public void ValidarCantidad_ConCantidadValida_DevuelveNull(int cantidad)
        {
            // Act
            string resultado = ReglasCompra.ValidarCantidad(cantidad);

            // Assert
            Assert.Null(resultado);
        }

        [Theory]
        [InlineData(0)]    // justo debajo del mínimo
        [InlineData(-1)]
        [InlineData(-50)]
        public void ValidarCantidad_ConCantidadMenorOIgualACero_DevuelveError(int cantidad)
        {
            // Act
            string resultado = ReglasCompra.ValidarCantidad(cantidad);

            // Assert
            Assert.Equal("Error: la cantidad debe ser mayor a 0.", resultado);
        }

        [Theory]
        [InlineData(11)]   // justo encima del máximo
        [InlineData(100)]
        public void ValidarCantidad_ConCantidadSobreElLimite_DevuelveErrorDeMaximo(int cantidad)
        {
            // Act
            string resultado = ReglasCompra.ValidarCantidad(cantidad);

            // Assert
            Assert.Equal("Error: stock máximo por pedido excedido (límite: 10 unidades).", resultado);
        }

        // ---------- Descuento de primera compra ----------

        [Fact]
        public void CalcularDescuentoPrimeraCompra_EsPrimeraCompraYSubtotalAlto_DevuelveVeinticinco()
        {
            decimal descuento = ReglasCompra.CalcularDescuentoPrimeraCompra(200m, true);

            Assert.Equal(25m, descuento);
        }

        [Fact]
        public void CalcularDescuentoPrimeraCompra_NoEsPrimeraCompra_DevuelveCero()
        {
            decimal descuento = ReglasCompra.CalcularDescuentoPrimeraCompra(200m, false);

            Assert.Equal(0m, descuento);
        }

        [Fact]
        public void CalcularDescuentoPrimeraCompra_SubtotalMenorAlDescuento_NoSuperaElSubtotal()
        {
            // Valor límite: el total nunca puede quedar negativo
            decimal descuento = ReglasCompra.CalcularDescuentoPrimeraCompra(10m, true);

            Assert.Equal(10m, descuento);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        public void CalcularDescuentoPrimeraCompra_ConSubtotalNoPositivo_DevuelveCero(int subtotal)
        {
            decimal descuento = ReglasCompra.CalcularDescuentoPrimeraCompra(subtotal, true);

            Assert.Equal(0m, descuento);
        }

        // ---------- Tabla de decisión de la compra ----------

        [Fact]
        public void ValidarCompra_ConTodoCorrecto_DevuelveNull()
        {
            Producto producto = new Producto(1, "Mouse", "Perifericos", 80m, 10);
            Carrito carrito = CrearCarritoCon(producto, 2);

            string resultado = ReglasCompra.ValidarCompra(CrearUsuario(), carrito, MedioPago.Tarjeta);

            Assert.Null(resultado);
        }

        [Fact]
        public void ValidarCompra_SinUsuario_PideIniciarSesion()
        {
            Producto producto = new Producto(1, "Mouse", "Perifericos", 80m, 10);

            string resultado = ReglasCompra.ValidarCompra(null, CrearCarritoCon(producto, 1), MedioPago.Tarjeta);

            Assert.Equal("Error: sesión requerida, redirigiendo al login.", resultado);
        }

        [Fact]
        public void ValidarCompra_ConCarritoNulo_DevuelveCarritoVacio()
        {
            string resultado = ReglasCompra.ValidarCompra(CrearUsuario(), null, MedioPago.Tarjeta);

            Assert.Equal("Error: el carrito está vacío.", resultado);
        }

        [Fact]
        public void ValidarCompra_ConCarritoSinItems_DevuelveCarritoVacio()
        {
            string resultado = ReglasCompra.ValidarCompra(CrearUsuario(), new Carrito(CrearUsuario()), MedioPago.Tarjeta);

            Assert.Equal("Error: el carrito está vacío.", resultado);
        }

        [Fact]
        public void ValidarCompra_ConCantidadSobreElLimite_DevuelveErrorDeCantidad()
        {
            Producto producto = new Producto(1, "Mouse", "Perifericos", 80m, 100);

            string resultado = ReglasCompra.ValidarCompra(CrearUsuario(), CrearCarritoCon(producto, 11), MedioPago.Tarjeta);

            Assert.Equal("Error: stock máximo por pedido excedido (límite: 10 unidades).", resultado);
        }

        [Fact]
        public void ValidarCompra_ConProductoInactivo_DevuelveNoDisponible()
        {
            Producto producto = new Producto(1, "Mouse", "Perifericos", 80m, 10);
            producto.Activo = false;

            string resultado = ReglasCompra.ValidarCompra(CrearUsuario(), CrearCarritoCon(producto, 1), MedioPago.Tarjeta);

            Assert.Equal("Error: el producto 'Mouse' ya no está disponible.", resultado);
        }

        [Fact]
        public void ValidarCompra_ConStockInsuficiente_DevuelveErrorDeStock()
        {
            Producto producto = new Producto(1, "Mouse", "Perifericos", 80m, 1);

            string resultado = ReglasCompra.ValidarCompra(CrearUsuario(), CrearCarritoCon(producto, 2), MedioPago.Tarjeta);

            Assert.Equal("Error: stock insuficiente para 'Mouse'.", resultado);
        }

        [Fact]
        public void ValidarCompra_ConStockIgualALaCantidad_EsValida()
        {
            // Valor límite: pedir exactamente todo el stock disponible
            Producto producto = new Producto(1, "Mouse", "Perifericos", 80m, 3);

            string resultado = ReglasCompra.ValidarCompra(CrearUsuario(), CrearCarritoCon(producto, 3), MedioPago.Tarjeta);

            Assert.Null(resultado);
        }

        [Fact]
        public void ValidarCompra_SinMedioDePago_DevuelveErrorDePago()
        {
            Producto producto = new Producto(1, "Mouse", "Perifericos", 80m, 10);

            string resultado = ReglasCompra.ValidarCompra(CrearUsuario(), CrearCarritoCon(producto, 1), MedioPago.Ninguno);

            Assert.Equal("Error: medio de pago inválido, el pedido no se procesa.", resultado);
        }

        // ---------- Costo de envío (regla nueva, desarrollada con TDD) ----------

        [Fact]
        public void CalcularCostoEnvio_ConRecojoEnTienda_EsGratis()
        {
            decimal costo = ReglasCompra.CalcularCostoEnvio(50m, TipoEntrega.RecojoEnTienda);

            Assert.Equal(0m, costo);
        }

        [Fact]
        public void CalcularCostoEnvio_DeliveryBajoElMinimoGratis_CobraDoceSoles()
        {
            // Valor límite: 199.99 es lo máximo que todavía paga envío
            decimal costo = ReglasCompra.CalcularCostoEnvio(199.99m, TipoEntrega.Delivery);

            Assert.Equal(12m, costo);
        }

        [Fact]
        public void CalcularCostoEnvio_DeliveryDesdeElMinimoGratis_EsGratis()
        {
            // Valor límite: con exactamente S/ 200 el envío ya es gratis
            decimal costo = ReglasCompra.CalcularCostoEnvio(200m, TipoEntrega.Delivery);

            Assert.Equal(0m, costo);
        }

        [Fact]
        public void CalcularCostoEnvio_DeliveryConSubtotalCero_NoCobra()
        {
            decimal costo = ReglasCompra.CalcularCostoEnvio(0m, TipoEntrega.Delivery);

            Assert.Equal(0m, costo);
        }
    }
}
