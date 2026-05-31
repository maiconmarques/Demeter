using Demeter.Domain.Entities;
using Xunit;

namespace Demeter.Tests.Domain;

public class HortaTests
{
    [Fact]
    public void Nao_Deve_Criar_Horta_Com_Nome_Vazio()
    {
        Assert.Throws<ArgumentException>(() =>
            new Horta("", "Descricao"));
    }

    [Fact]
    public void Nao_Deve_Criar_Horta_Com_Descricao_Vazia()
    {
        Assert.Throws<ArgumentException>(() =>
            new Horta("Nome", ""));
    }

    [Fact]
    public void Nao_Deve_Adicionar_Sensor_Nulo()
    {
        var horta = new Horta("Horta", "Descricao");

        Assert.Throws<ArgumentNullException>(() =>
            horta.AdicionarSensor(null));
    }
}