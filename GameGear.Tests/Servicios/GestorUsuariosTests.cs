using GameGear.Core;
using GameGear.Core.Services;
using Xunit;

namespace GameGear.Tests
{
    public class GestorUsuariosTests
    {
        [Fact]
        public void IniciarSesion_ConCredencialesValidas_DevuelveBienvenida()
        {
            // Arrange
            GestorUsuarios gestor = new GestorUsuarios();

            // Act
            string resultado = gestor.IniciarSesion("alberth@gamegear.com", "123456", out Usuario usuarioLogueado);

            // Assert
            Assert.Equal("Bienvenido, Alberth. Sesión iniciada como Administrador.", resultado);
        }

        [Fact]
        public void Registrar_ConDatosValidos_DevuelveCuentaCreada()
        {
            // Arrange
            GestorUsuarios gestor = new GestorUsuarios();

            // Act
            string resultado = gestor.Registrar("Maria Lopez", "maria@correo.com", "clave123", "clave123");

            // Assert
            Assert.Equal("Cuenta creada correctamente. Ya puede iniciar sesión.", resultado);
        }

        [Fact]
        public void IniciarSesion_ConCredencialesValidas_EntregaElUsuarioLogueado()
        {
            GestorUsuarios gestor = new GestorUsuarios();

            gestor.IniciarSesion("cliente@gamegear.com", "abcdef", out Usuario usuario);

            Assert.NotNull(usuario);
            Assert.Equal(RolUsuario.Cliente, usuario.Rol);
        }

        [Fact]
        public void IniciarSesion_IgnoraMayusculasEnElCorreo()
        {
            GestorUsuarios gestor = new GestorUsuarios();

            gestor.IniciarSesion("ALBERTH@GAMEGEAR.COM", "123456", out Usuario usuario);

            Assert.NotNull(usuario);
        }

        [Fact]
        public void IniciarSesion_ConCamposVacios_DevuelveErrorYNoHayUsuario()
        {
            GestorUsuarios gestor = new GestorUsuarios();

            string resultado = gestor.IniciarSesion("", "", out Usuario usuario);

            Assert.Equal("Error: debe ingresar el correo y la contraseña.", resultado);
            Assert.Null(usuario);
        }

        [Fact]
        public void IniciarSesion_ConCorreoInexistente_DevuelveError()
        {
            GestorUsuarios gestor = new GestorUsuarios();

            string resultado = gestor.IniciarSesion("nadie@correo.com", "123456", out Usuario usuario);

            Assert.Equal("Error: no existe una cuenta con ese correo.", resultado);
            Assert.Null(usuario);
        }

        [Fact]
        public void IniciarSesion_ConContrasenaIncorrecta_DevuelveError()
        {
            GestorUsuarios gestor = new GestorUsuarios();

            string resultado = gestor.IniciarSesion("alberth@gamegear.com", "mala", out Usuario usuario);

            Assert.Equal("Error: contraseña incorrecta.", resultado);
            Assert.Null(usuario);
        }

        [Fact]
        public void Registrar_ConCorreoYaExistente_DevuelveError()
        {
            GestorUsuarios gestor = new GestorUsuarios();

            string resultado = gestor.Registrar("Otro Admin", "alberth@gamegear.com", "clave123", "clave123");

            Assert.Equal("Error: ya existe una cuenta con ese correo.", resultado);
        }

        [Fact]
        public void Registrar_ConDatosInvalidos_DevuelveElErrorDeLaRegla()
        {
            GestorUsuarios gestor = new GestorUsuarios();

            string resultado = gestor.Registrar("Maria", "maria@correo.com", "123", "123");

            Assert.Equal("Error: la contraseña debe tener al menos 6 caracteres.", resultado);
        }

        [Fact]
        public void Registrar_UsuarioNuevo_PuedeIniciarSesionComoCliente()
        {
            GestorUsuarios gestor = new GestorUsuarios();
            gestor.Registrar("Maria Lopez", "maria@correo.com", "clave123", "clave123");

            gestor.IniciarSesion("maria@correo.com", "clave123", out Usuario usuario);

            Assert.NotNull(usuario);
            Assert.Equal(RolUsuario.Cliente, usuario.Rol);
        }

        [Fact]
        public void ObtenerPorId_ConIdInexistente_DevuelveNull()
        {
            Assert.Null(new GestorUsuarios().ObtenerPorId(999));
        }

        // ---------- Perfil ----------

        private static Usuario DatosDePerfil(int id, string email = "nuevo@correo.com", string dni = "12345678")
        {
            return new Usuario(id, "Camila", email, "", RolUsuario.Cliente)
            {
                Apellidos = "Yauri",
                Dni = dni,
                Telefono = "987654321",
                Direccion = "Av. Principal 123",
                Ciudad = "Arequipa"
            };
        }

        [Fact]
        public void ActualizarPerfil_ConDatosValidos_GuardaLosCambios()
        {
            GestorUsuarios gestor = new GestorUsuarios();

            string resultado = gestor.ActualizarPerfil(DatosDePerfil(2));

            Assert.Equal("Tus datos se actualizaron correctamente.", resultado);
            Assert.Equal("Arequipa", gestor.ObtenerPorId(2).Ciudad);
        }

        [Fact]
        public void ActualizarPerfil_ConUsuarioInexistente_DevuelveError()
        {
            Assert.Equal("Error: el usuario no existe.", new GestorUsuarios().ActualizarPerfil(DatosDePerfil(999)));
        }

        [Fact]
        public void ActualizarPerfil_ConDatosInvalidos_DevuelveElErrorDeLaRegla()
        {
            GestorUsuarios gestor = new GestorUsuarios();

            string resultado = gestor.ActualizarPerfil(DatosDePerfil(2, dni: "123"));

            Assert.Equal("Error: el DNI debe tener exactamente 8 dígitos.", resultado);
        }

        [Fact]
        public void ActualizarPerfil_ConCorreoDeOtraCuenta_DevuelveError()
        {
            GestorUsuarios gestor = new GestorUsuarios();

            string resultado = gestor.ActualizarPerfil(DatosDePerfil(2, email: "alberth@gamegear.com"));

            Assert.Equal("Error: ese correo ya pertenece a otra cuenta.", resultado);
        }

        [Fact]
        public void ActualizarPerfil_ConDniDeOtraCuenta_DevuelveError()
        {
            GestorUsuarios gestor = new GestorUsuarios();
            gestor.ActualizarPerfil(DatosDePerfil(1, email: "alberth@gamegear.com", dni: "11111111"));

            string resultado = gestor.ActualizarPerfil(DatosDePerfil(2, dni: "11111111"));

            Assert.Equal("Error: ese DNI ya está registrado en otra cuenta.", resultado);
        }

        // ---------- Cambio de contraseña ----------

        [Fact]
        public void CambiarPassword_ConDatosValidos_PermiteEntrarConLaNueva()
        {
            GestorUsuarios gestor = new GestorUsuarios();

            string resultado = gestor.CambiarPassword(2, "abcdef", "nueva123", "nueva123");
            gestor.IniciarSesion("cliente@gamegear.com", "nueva123", out Usuario usuario);

            Assert.Equal("Tu contraseña se cambió correctamente.", resultado);
            Assert.NotNull(usuario);
        }

        [Fact]
        public void CambiarPassword_ConActualIncorrecta_DevuelveError()
        {
            string resultado = new GestorUsuarios().CambiarPassword(2, "equivocada", "nueva123", "nueva123");

            Assert.Equal("Error: la contraseña actual es incorrecta.", resultado);
        }

        [Fact]
        public void CambiarPassword_ConUsuarioInexistente_DevuelveError()
        {
            string resultado = new GestorUsuarios().CambiarPassword(999, "abcdef", "nueva123", "nueva123");

            Assert.Equal("Error: el usuario no existe.", resultado);
        }

        [Fact]
        public void CambiarPassword_ConNuevaCorta_DevuelveErrorDeLaRegla()
        {
            string resultado = new GestorUsuarios().CambiarPassword(2, "abcdef", "123", "123");

            Assert.Equal("Error: la nueva contraseña debe tener al menos 6 caracteres.", resultado);
        }
    }
}
