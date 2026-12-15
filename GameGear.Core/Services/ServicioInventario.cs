using System;
using GameGear.Core.Interfaces;

namespace GameGear.Core.Services
{
    // Avisa al administrador de los productos que necesitan reposición.
    public class ServicioInventario
    {
        private readonly IGestorProductos productos;
        private readonly INotificador notificador;

        public ServicioInventario(IGestorProductos productos, INotificador notificador)
        {
            this.productos = productos;
            this.notificador = notificador;
        }

        // Devuelve cuántos avisos se enviaron. Código mínimo para pasar las pruebas (paso VERDE).
        public int NotificarStockBajo()
        {
            int enviados = 0;

            foreach (Producto producto in productos.ObtenerStockBajo())
            {
                if (producto.Stock == 0)
                {
                    notificador.EnviarAlertaAgotado(producto);
                }
                else
                {
                    notificador.EnviarAlertaStockBajo(producto);
                }

                enviados++;
            }

            return enviados;
        }
    }
}
