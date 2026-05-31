using Demeter.Domain.Entities;
using Xunit;

namespace Demeter.Tests.Domain;

public class ModuloIrrigacaoTests
{
    [Fact]
    public void DeveCriarModuloDesativado()
    {
        var modulo = new ModuloIrrigacao("Irrigador 1");

        Assert.Equal("Irrigador 1", modulo.Nome);
        Assert.False(modulo.Ativo);
        Assert.NotEqual(Guid.Empty, modulo.Id);
    }

    [Fact]
    public void DeveAtivarModulo()
    {
        var modulo = new ModuloIrrigacao("Irrigador 1");

        modulo.Ativar();

        Assert.True(modulo.Ativo);
    }

    [Fact]
    public void DeveDesativarModulo()
    {
        var modulo = new ModuloIrrigacao("Irrigador 1");

        modulo.Ativar();

        modulo.Desativar();

        Assert.False(modulo.Ativo);
    }
}