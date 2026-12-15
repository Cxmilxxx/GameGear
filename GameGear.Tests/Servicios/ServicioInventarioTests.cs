using System.Collections.Generic;
using GameGear.Core;
using GameGear.Core.Interfaces;
using GameGear.Core.Services;
using Moq;
using Xunit;

namespace GameGear.Tests
{
    // Pruebas con MOCK (Moq). Se aísla la dependencia externa INotificador:
    //   - IGestorProductos es un STUB: solo da datos (Setup ... Returns). No se verifica.
    //   - INotificador es un MOCK: lo importante es comprobar que SE USÓ (Verify).
    public class ServicioInventarioTests
    {
        private readonly Mock<IGestorProductos> gestorProductos = new Mock<IGestorProductos>();
        private readonly Mock<INotificador> notificador = new Mock<INotificador>();

        private ServicioInventario CrearServicio()
        {
            return new ServicioInventario(gestorProductos.Object, notificador.Object);
        }

        [Fact]
        public void NotificarStockBajo_ConProductoConPocoStock_EnviaAlertaDeStockBajo()
        {
            // Arrange
            Producto mouse = new Producto(1, "Mouse", "Perifericos", 80m, 3);   // 3 <= mínimo (5)
            gestorProductos.Setup(g => g.ObtenerStockBajo()).Returns(new List<Producto> { mouse });

            // Act
            int enviados = CrearServicio().NotificarStockBajo();

            // Assert
            Assert.Equal(1, enviados);
            notificador.Verify(n => n.EnviarAlertaStockBajo(mouse), Times.Once());
            notificador.Verify(n => n.EnviarAlertaAgotado(It.IsAny<Producto>()), Times.Never());
        }

        [Fact]
        public void NotificarStockBajo_ConProductoAgotado_EnviaAlertaDeAgotado()
        {
            // Arrange
            Producto silla = new Producto(2, "Silla", "Sillas", 600m, 0);
            gestorProductos.Setup(g => g.ObtenerStockBajo()).Returns(new List<Producto> { silla });

            // Act
            int enviados = CrearServicio().NotificarStockBajo();

            // Assert
            Assert.Equal(1, enviados);
            notificador.Verify(n => n.EnviarAlertaAgotado(silla), Times.Once());
            notificador.Verify(n => n.EnviarAlertaStockBajo(It.IsAny<Producto>()), Times.Never());
        }

        [Fact]
        public void NotificarStockBajo_SinProductosBajos_NoEnviaNingunaAlerta()
        {
            // Arrange
            gestorProductos.Setup(g => g.ObtenerStockBajo()).Returns(new List<Producto>());

            // Act
            int enviados = CrearServicio().NotificarStockBajo();

            // Assert
            Assert.Equal(0, enviados);
            notificador.Verify(n => n.EnviarAlertaStockBajo(It.IsAny<Producto>()), Times.Never());
            notificador.Verify(n => n.EnviarAlertaAgotado(It.IsAny<Producto>()), Times.Never());
        }

        [Fact]
        public void NotificarStockBajo_ConVariosProductos_AvisaUnaVezPorCadaUno()
        {
            // Arrange
            Producto mouse = new Producto(1, "Mouse", "Perifericos", 80m, 2);
            Producto teclado = new Producto(2, "Teclado", "Perifericos", 190m, 5);   // límite: igual al mínimo
            Producto silla = new Producto(3, "Silla", "Sillas", 600m, 0);
            gestorProductos.Setup(g => g.ObtenerStockBajo()).Returns(new List<Producto> { mouse, teclado, silla });

            // Act
            int enviados = CrearServicio().NotificarStockBajo();

            // Assert
            Assert.Equal(3, enviados);
            notificador.Verify(n => n.EnviarAlertaStockBajo(mouse), Times.Once());
            notificador.Verify(n => n.EnviarAlertaStockBajo(teclado), Times.Once());
            notificador.Verify(n => n.EnviarAlertaAgotado(silla), Times.Once());
        }
    }
}
