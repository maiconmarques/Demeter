using Demeter.Domain.Aggregates;
using Demeter.Domain.Entities;
using Xunit;

namespace Demeter.Tests.Domain;

public class HortaAggregateTests
{
    [Fact]
    public void DeveCriarAggregateComHorta()
    {
        var horta = new Horta(
            "Horta Principal",
            "Horta de testes");

        var aggregate = new HortaAggregate(horta);

        Assert.NotNull(aggregate.Horta);
        Assert.Equal(horta, aggregate.Horta);
        Assert.Empty(aggregate.Sensores);
    }

    [Fact]
    public void AdicionarSensor_DeveAdicionarNoAggregate()
    {
        var horta = new Horta(
            "Horta Principal",
            "Horta de testes");

        var aggregate = new HortaAggregate(horta);

        var sensor = new SensorUmidade("Sensor U1");

        aggregate.AdicionarSensor(sensor);

        Assert.Single(aggregate.Sensores);
        Assert.Contains(sensor, aggregate.Sensores);
    }

    [Fact]
    public void AdicionarSensor_DeveAdicionarNaHorta()
    {
        var horta = new Horta(
            "Horta Principal",
            "Horta de testes");

        var aggregate = new HortaAggregate(horta);

        var sensor = new SensorTemperatura("Sensor T1");

        aggregate.AdicionarSensor(sensor);

        Assert.Single(horta.Sensores);
        Assert.Contains(sensor, horta.Sensores);
    }

    [Fact]
    public void AdicionarMultiplosSensores_DeveManterTodos()
    {
        var horta = new Horta(
            "Horta Principal",
            "Horta de testes");

        var aggregate = new HortaAggregate(horta);

        aggregate.AdicionarSensor(
            new SensorUmidade("U1"));

        aggregate.AdicionarSensor(
            new SensorTemperatura("T1"));

        aggregate.AdicionarSensor(
            new SensorLuminosidade("L1"));

        Assert.Equal(3, aggregate.Sensores.Count);
        Assert.Equal(3, horta.Sensores.Count);
    }
}