using System;
using GameGear.Core.Reglas;
using Xunit;

namespace GameGear.Tests.Reglas
{
    public class ReglasPerfilTests
    {
        // Atajo: valida un perfil válido cambiando solo el dato que interesa
        private static string Validar(string nombre = "Camila", string apellidos = "Yauri", string email = "cami@correo.com",
                                      string dni = "12345678", string telefono = "987654321",
                                      DateTime? nacimiento = null, string direccion = "Av. Siempre Viva 123", string ciudad = "Arequipa")
        {
            return ReglasPerfil.ValidarDatos(nombre, apellidos, email, dni, telefono, nacimiento, direccion, ciudad);
        }

        [Fact]
        public void ValidarDatos_ConPerfilCompletoValido_DevuelveNull()
        {
            Assert.Null(Validar(nacimiento: DateTime.Today.AddYears(-25)));
        }

        [Fact]
        public void ValidarDatos_SoloConCamposObligatorios_DevuelveNull()
        {
            Assert.Null(Validar(apellidos: "", dni: "", telefono: "", direccion: null, ciudad: null));
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void ValidarDatos_SinNombre_DevuelveNombreObligatorio(string nombre)
        {
            Assert.Equal("Error: el nombre es obligatorio.", Validar(nombre: nombre));
        }

        [Theory]
        [InlineData("A")]          // 1 letra: debajo del mínimo
        [InlineData("Juan3")]      // con número
        [InlineData("Ju@n")]       // con símbolo
        public void ValidarDatos_ConNombreInvalido_DevuelveErrorDeNombre(string nombre)
        {
            Assert.Equal("Error: el nombre debe tener entre 2 y 100 letras (sin números ni símbolos).",
                Validar(nombre: nombre));
        }

        [Fact]
        public void ValidarDatos_ConNombreDeDosLetrasConTilde_EsValido()
        {
            Assert.Null(Validar(nombre: "Ñu"));
        }

        [Fact]
        public void ValidarDatos_ConApellidosConNumeros_DevuelveErrorDeApellidos()
        {
            Assert.Equal("Error: los apellidos deben tener hasta 100 letras (sin números ni símbolos).",
                Validar(apellidos: "Yauri2"));
        }

        [Fact]
        public void ValidarDatos_SinCorreo_DevuelveCorreoObligatorio()
        {
            Assert.Equal("Error: el correo es obligatorio.", Validar(email: ""));
        }

        [Fact]
        public void ValidarDatos_ConCorreoMalFormado_DevuelveErrorDeFormato()
        {
            Assert.Equal("Error: el correo no tiene un formato válido.", Validar(email: "cami@"));
        }

        [Theory]
        [InlineData("1234567")]     // 7 dígitos
        [InlineData("123456789")]   // 9 dígitos
        [InlineData("1234567a")]    // con letra
        public void ValidarDatos_ConDniInvalido_DevuelveErrorDeDni(string dni)
        {
            Assert.Equal("Error: el DNI debe tener exactamente 8 dígitos.", Validar(dni: dni));
        }

        [Theory]
        [InlineData("887654321")]   // no empieza con 9
        [InlineData("98765432")]    // 8 dígitos
        [InlineData("9876543210")]  // 10 dígitos
        public void ValidarDatos_ConTelefonoInvalido_DevuelveErrorDeTelefono(string telefono)
        {
            Assert.Equal("Error: el teléfono debe tener 9 dígitos y empezar con 9.", Validar(telefono: telefono));
        }

        [Fact]
        public void ValidarDatos_ConFechaFutura_DevuelveError()
        {
            Assert.Equal("Error: la fecha de nacimiento no puede ser futura.",
                Validar(nacimiento: DateTime.Today.AddDays(1)));
        }

        [Fact]
        public void ValidarDatos_ConMenorDe18_DevuelveErrorDeEdad()
        {
            // Valor límite: mañana cumple 18 -> todavía tiene 17
            DateTime nacimiento = DateTime.Today.AddYears(-18).AddDays(1);

            Assert.Equal("Error: debes ser mayor de 18 años.", Validar(nacimiento: nacimiento));
        }

        [Fact]
        public void ValidarDatos_ConExactamente18_EsValido()
        {
            // Valor límite: hoy cumple 18
            Assert.Null(Validar(nacimiento: DateTime.Today.AddYears(-18)));
        }

        [Fact]
        public void ValidarDatos_ConMasDe120Anios_DevuelveFechaNoValida()
        {
            Assert.Equal("Error: la fecha de nacimiento no es válida.",
                Validar(nacimiento: DateTime.Today.AddYears(-121)));
        }

        [Fact]
        public void ValidarDatos_ConDireccionDe201Caracteres_DevuelveError()
        {
            Assert.Equal("Error: la dirección no puede superar los 200 caracteres.",
                Validar(direccion: new string('a', 201)));
        }

        [Fact]
        public void ValidarDatos_ConCiudadDe101Caracteres_DevuelveError()
        {
            Assert.Equal("Error: la ciudad no puede superar los 100 caracteres.",
                Validar(ciudad: new string('a', 101)));
        }

        // ---------- Cambio de contraseña ----------

        [Fact]
        public void ValidarCambioPassword_ConDatosValidos_DevuelveNull()
        {
            Assert.Null(ReglasPerfil.ValidarCambioPassword("vieja123", "nueva123", "nueva123"));
        }

        [Theory]
        [InlineData("", "nueva123", "nueva123")]
        [InlineData("vieja123", "", "nueva123")]
        [InlineData("vieja123", "nueva123", "")]
        public void ValidarCambioPassword_ConCampoVacio_DevuelveError(string actual, string nueva, string confirmar)
        {
            Assert.Equal("Error: completa la contraseña actual, la nueva y su confirmación.",
                ReglasPerfil.ValidarCambioPassword(actual, nueva, confirmar));
        }

        [Fact]
        public void ValidarCambioPassword_ConNuevaCorta_DevuelveError()
        {
            Assert.Equal("Error: la nueva contraseña debe tener al menos 6 caracteres.",
                ReglasPerfil.ValidarCambioPassword("vieja123", "12345", "12345"));
        }

        [Fact]
        public void ValidarCambioPassword_ConNuevaIgualALaActual_DevuelveError()
        {
            Assert.Equal("Error: la nueva contraseña debe ser distinta de la actual.",
                ReglasPerfil.ValidarCambioPassword("vieja123", "vieja123", "vieja123"));
        }

        [Fact]
        public void ValidarCambioPassword_ConConfirmacionDistinta_DevuelveError()
        {
            Assert.Equal("Error: las contraseñas nuevas no coinciden.",
                ReglasPerfil.ValidarCambioPassword("vieja123", "nueva123", "otra1234"));
        }
    }
}
