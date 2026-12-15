using System.Collections.Generic;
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

        // Devuelve cuántos avisos se enviaron.
        public int NotificarStockBajo()
        {
            List<Producto> porReponer = productos.ObtenerStockBajo();

            foreach (Producto producto in porReponer)
            {
                Avisar(producto);
            }

            return porReponer.Count;
        }

        // Un producto sin unidades es más urgente que uno con poco stock
        private void Avisar(Producto producto)
        {
            if (producto.Stock == 0)
            {
                notificador.EnviarAlertaAgotado(producto);
                return;
            }

            notificador.EnviarAlertaStockBajo(producto);
        }
    }
}
