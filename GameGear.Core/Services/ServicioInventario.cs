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

        // Devuelve cuántos avisos se enviaron. Aún sin implementar (paso ROJO del TDD, ciclo 2).
        public int NotificarStockBajo()
        {
            throw new NotImplementedException();
        }
    }
}
