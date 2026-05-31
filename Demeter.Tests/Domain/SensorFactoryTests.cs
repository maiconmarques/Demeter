using Demeter.Domain.Entities;
using Demeter.Domain.Factories;
using Xunit;

namespace Demeter.Tests.Domain;

public class SensorFactoryTests
{
    [Fact]
    public void DeveCriarSensorUmidade()
    {
        var factory = new SensorFactory();

        var sensor = factory.CriarUmidade("Sensor U");

        Assert.NotNull(sensor);
        Assert.IsType<SensorUmidade>(sensor);
        Assert.Equal("Sensor U", sensor.Nome);
    }

    [Fact]
    public void DeveCriarSensorTemperatura()
    {
        var factory = new SensorFactory();

        var sensor = factory.CriarTemperatura("Sensor T");

        Assert.NotNull(sensor);
        Assert.IsType<SensorTemperatura>(sensor);
        Assert.Equal("Sensor T", sensor.Nome);
    }

    [Fact]
    public void DeveCriarSensorLuminosidade()
    {
        var factory = new SensorFactory();

        var sensor = factory.CriarLuminosidade("Sensor L");

        Assert.NotNull(sensor);
        Assert.IsType<SensorLuminosidade>(sensor);
        Assert.Equal("Sensor L", sensor.Nome);
    }
}