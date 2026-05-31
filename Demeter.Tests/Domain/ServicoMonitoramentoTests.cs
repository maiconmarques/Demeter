using Demeter.Domain.Entities;
using Demeter.Domain.Services;
using Xunit;

namespace Demeter.Tests.Domain;

public class ServicoMonitoramentoTests
{
    [Fact]
    public void DeveRetornarTrueQuandoSensorEstiverAtivo()
    {
        var sensor = new SensorUmidade("Sensor U");
        var servico = new ServicoMonitoramento();

        var resultado = servico.SensorAtivo(sensor);

        Assert.True(resultado);
    }

    [Fact]
    public void DeveRetornarFalseQuandoSensorEstiverDesativado()
    {
        var sensor = new SensorUmidade("Sensor U");
        sensor.Desativar();

        var servico = new ServicoMonitoramento();

        var resultado = servico.SensorAtivo(sensor);

        Assert.False(resultado);
    }

    [Fact]
    public void DeveObterLeituraDoSensor()
    {
        var sensor = new SensorUmidade("Sensor U");
        var servico = new ServicoMonitoramento();

        var leitura = servico.ObterLeitura(sensor);

        Assert.IsType<double>(leitura);
    }
}