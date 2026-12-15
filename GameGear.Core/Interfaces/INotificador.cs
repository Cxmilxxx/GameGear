namespace GameGear.Core.Interfaces
{
    // Dependencia EXTERNA: el medio por el que se avisa al administrador
    // (correo, SMS, Slack...). Al ser una interfaz, las pruebas la reemplazan
    // con un mock de Moq y no se envía nada de verdad.
    public interface INotificador
    {
        void EnviarAlertaStockBajo(Producto producto);
        void EnviarAlertaAgotado(Producto producto);
    }
}
