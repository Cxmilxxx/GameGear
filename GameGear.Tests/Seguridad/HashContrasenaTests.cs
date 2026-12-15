using GameGear.Core.Seguridad;
using Xunit;

namespace GameGear.Tests.Seguridad
{
    public class HashContrasenaTests
    {
        [Fact]
        public void Crear_ConUnaContrasena_NoGuardaElTextoPlano()
        {
            string hash = HashContrasena.Crear("clave123");

            Assert.DoesNotContain("clave123", hash);
            Assert.Equal(3, hash.Split('.').Length);   // iteraciones.sal.hash
        }

        [Fact]
        public void Crear_DosVecesLaMismaContrasena_GeneraHashesDistintosPorLaSal()
        {
            Assert.NotEqual(HashContrasena.Crear("clave123"), HashContrasena.Crear("clave123"));
        }

        [Fact]
        public void Verificar_ConLaContrasenaCorrecta_DevuelveTrue()
        {
            string hash = HashContrasena.Crear("clave123");

            Assert.True(HashContrasena.Verificar("clave123", hash));
        }

        [Fact]
        public void Verificar_ConUnaContrasenaIncorrecta_DevuelveFalse()
        {
            string hash = HashContrasena.Crear("clave123");

            Assert.False(HashContrasena.Verificar("otraClave", hash));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("texto-sin-formato")]
        [InlineData("abc.def.ghi")]            // iteraciones no numéricas
        [InlineData("1000.@@@.@@@")]           // Base64 inválido
        public void Verificar_ConHashInvalido_DevuelveFalse(string hashGuardado)
        {
            Assert.False(HashContrasena.Verificar("clave123", hashGuardado));
        }
    }
}
