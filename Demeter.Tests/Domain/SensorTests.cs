using Demeter.Domain.Entities;
using Xunit;

namespace Demeter.Tests.Domain;

public class SensorTests
{
    [Fact]
    public void SensorUmidade_DeveRetornarValor()
    {
        var sensor = new SensorUmidade("Umidade");

        var valor = sensor.LerValor();

        Assert.Equal(60, valor);
    }

    [Fact]
    public void SensorTemperatura_DeveRetornarValor()
    {
        var sensor = new SensorTemperatura("Temp");

        var valor = sensor.LerValor();

        Assert.Equal(22, valor);
    }

    [Fact]
    public void SensorPodeSerDesativado()
    {
        var sensor = new SensorUmidade("Umidade");

        sensor.Desativar();

        Assert.False(sensor.Ativo);
    }
}