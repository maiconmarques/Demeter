using Demeter.Domain.Entities;
using Xunit;

namespace Demeter.Tests.Domain;

public class UsuarioTests
{
    [Fact]
    public void DeveCriarUsuarioCorretamente()
    {
        var usuario = new Usuario(
            "Maicon",
            "maicon@email.com");

        Assert.NotEqual(Guid.Empty, usuario.Id);
        Assert.Equal("Maicon", usuario.Nome);
        Assert.Equal("maicon@email.com", usuario.Email);
    }
}