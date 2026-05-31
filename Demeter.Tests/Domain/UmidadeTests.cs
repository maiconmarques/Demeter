using Demeter.Domain.ValueObjects;
using Xunit;

namespace Demeter.Tests.Domain;

public class UmidadeTests
{
    [Fact]
    public void DeveCriarUmidadeComValorValido()
    {
        var umidade = new Umidade(50);

        Assert.Equal(50, umidade.Valor);
    }

    [Fact]
    public void DeveAceitarValorZero()
    {
        var umidade = new Umidade(0);

        Assert.Equal(0, umidade.Valor);
    }

    [Fact]
    public void DeveAceitarValorCem()
    {
        var umidade = new Umidade(100);

        Assert.Equal(100, umidade.Valor);
    }

    [Fact]
    public void DeveLancarExcecaoQuandoMenorQueZero()
    {
        Assert.Throws<ArgumentException>(() =>
            new Umidade(-1));
    }

    [Fact]
    public void DeveLancarExcecaoQuandoMaiorQueCem()
    {
        Assert.Throws<ArgumentException>(() =>
            new Umidade(101));
    }
}