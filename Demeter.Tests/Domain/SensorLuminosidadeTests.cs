using Demeter.Domain.Entities;
using Xunit;

namespace Demeter.Tests.Domain;

public class SensorLuminosidadeTests
{
    [Fact]
    public void DeveRetornarValorDeLuminosidade()
    {
        var sensor = new SensorLuminosidade("Sensor Luz");

        var valor = sensor.LerValor();

        Assert.Equal(800, valor);
    }
}