using GameGear.Core.Reglas;
using Xunit;

namespace GameGear.Tests.Reglas
{
    public class ReglasUsuarioTests
    {
        [Fact]
        public void ValidarCamposLogin_ConDatosCompletos_DevuelveNull()
        {
            Assert.Null(ReglasUsuario.ValidarCamposLogin("a@b.com", "123456"));
        }

        [Theory]
        [InlineData("", "123456")]
        [InlineData("a@b.com", "")]
        [InlineData("   ", "123456")]
        [InlineData(null, null)]
        public void ValidarCamposLogin_ConCamposVacios_DevuelveError(string email, string password)
        {
            Assert.Equal("Error: debe ingresar el correo y la contraseña.",
                ReglasUsuario.ValidarCamposLogin(email, password));
        }

        [Fact]
        public void ValidarRegistro_ConDatosValidos_DevuelveNull()
        {
            Assert.Null(ReglasUsuario.ValidarRegistro("Maria", "maria@correo.com", "clave123", "clave123"));
        }

        [Theory]
        [InlineData("", "maria@correo.com", "clave123", "clave123")]
        [InlineData("Maria", "", "clave123", "clave123")]
        [InlineData("Maria", "maria@correo.com", "", "clave123")]
        [InlineData("Maria", "maria@correo.com", "clave123", "")]
        public void ValidarRegistro_ConCampoVacio_DevuelveTodosObligatorios(string nombre, string email, string pass, string confirmar)
        {
            Assert.Equal("Error: todos los campos son obligatorios.",
                ReglasUsuario.ValidarRegistro(nombre, email, pass, confirmar));
        }

        [Fact]
        public void ValidarRegistro_ConCorreoSinArroba_DevuelveErrorDeFormato()
        {
            Assert.Equal("Error: el correo no tiene un formato válido.",
                ReglasUsuario.ValidarRegistro("Maria", "mariacorreo.com", "clave123", "clave123"));
        }

        [Fact]
        public void ValidarRegistro_ConContrasenaDe5Caracteres_DevuelveErrorDeLargo()
        {
            // Valor límite: 5 caracteres es inválido
            Assert.Equal("Error: la contraseña debe tener al menos 6 caracteres.",
                ReglasUsuario.ValidarRegistro("Maria", "maria@correo.com", "12345", "12345"));
        }

        [Fact]
        public void ValidarRegistro_ConContrasenaDe6Caracteres_EsValido()
        {
            // Valor límite: 6 caracteres es lo mínimo permitido
            Assert.Null(ReglasUsuario.ValidarRegistro("Maria", "maria@correo.com", "123456", "123456"));
        }

        [Fact]
        public void ValidarRegistro_ConContrasenasDistintas_DevuelveErrorDeCoincidencia()
        {
            Assert.Equal("Error: las contraseñas no coinciden.",
                ReglasUsuario.ValidarRegistro("Maria", "maria@correo.com", "clave123", "clave124"));
        }

        [Theory]
        [InlineData("maria@correo.com", true)]
        [InlineData("  maria@correo.com  ", true)]
        [InlineData("maria@", false)]
        [InlineData("sin-arroba", false)]
        [InlineData("Maria <maria@correo.com>", false)]
        public void EmailTieneFormatoValido_SegunElTexto_DevuelveElEsperado(string email, bool esperado)
        {
            Assert.Equal(esperado, ReglasUsuario.EmailTieneFormatoValido(email));
        }
    }
}
