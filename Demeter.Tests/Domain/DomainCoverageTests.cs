using Demeter.Domain.Aggregates;
using Demeter.Domain.Entities;
using Demeter.Domain.Factories;
using Demeter.Domain.Services;
using Demeter.Domain.ValueObjects;
using Xunit;

namespace Demeter.Tests.Domain;

public class DomainCoverageTests
{
    [Fact]
    public void ModuloIrrigacao_DeveAtivarEDesativar()
    {
        var modulo = new ModuloIrrigacao("Modulo 1");

        Assert.False(modulo.Ativo);

        modulo.Ativar();
        Assert.True(modulo.Ativo);

        modulo.Desativar();
        Assert.False(modulo.Ativo);
    }

    [Fact]
    public void Usuario_DeveCriarCorretamente()
    {
        var usuario = new Usuario(
            "Maicon",
            "maicon@email.com");

        Assert.Equal("Maicon", usuario.Nome);
        Assert.Equal("maicon@email.com", usuario.Email);
    }

    [Fact]
    public void LeituraSensor_DeveCriarCorretamente()
    {
        var sensorId = Guid.NewGuid();

        var leitura = new LeituraSensor(
            sensorId,
            25.5);

        Assert.Equal(sensorId, leitura.SensorId);
        Assert.Equal(25.5, leitura.Valor);
    }

    [Fact]
    public void SensorFactory_DeveCriarTodosSensores()
    {
        var factory = new SensorFactory();

        var umidade = factory.CriarUmidade("U1");
        var temperatura = factory.CriarTemperatura("T1");
        var luminosidade = factory.CriarLuminosidade("L1");

        Assert.IsType<SensorUmidade>(umidade);
        Assert.IsType<SensorTemperatura>(temperatura);
        Assert.IsType<SensorLuminosidade>(luminosidade);
    }

    [Fact]
    public void ServicoMonitoramento_DeveRetornarEstadoDoSensor()
    {
        var sensor = new SensorUmidade("Sensor");

        var servico = new ServicoMonitoramento();

        Assert.True(servico.SensorAtivo(sensor));

        sensor.Desativar();

        Assert.False(servico.SensorAtivo(sensor));
    }

    [Fact]
    public void ServicoMonitoramento_DeveLerSensor()
    {
        var sensor = new SensorTemperatura("Temp");

        var servico = new ServicoMonitoramento();

        var valor = servico.ObterLeitura(sensor);

        Assert.True(valor >= 0);
    }

    [Fact]
    public void HortaAggregate_DeveAdicionarSensor()
    {
        var horta = new Horta(
            "Minha Horta",
            "Teste");

        var aggregate = new HortaAggregate(horta);

        var sensor = new SensorUmidade("U1");

        aggregate.AdicionarSensor(sensor);

        Assert.Single(aggregate.Sensores);
        Assert.Single(horta.Sensores);
    }

    [Fact]
    public void Temperatura_DeveCriarValorValido()
    {
        var temperatura = new Temperatura(25);

        Assert.Equal(25, temperatura.Valor);
    }

    [Fact]
    public void Umidade_DeveCriarValorValido()
    {
        var umidade = new Umidade(50);

        Assert.Equal(50, umidade.Valor);
    }

    [Fact]
    public void Localizacao_DeveCriarCorretamente()
    {
        var localizacao = new Localizacao(
            "São Paulo",
            "SP");

        Assert.Equal("São Paulo", localizacao.Cidade);
        Assert.Equal("SP", localizacao.Estado);
    }

    [Fact]
    public void Temperatura_DeveLancarExcecaoQuandoInvalida()
    {
        Assert.Throws<ArgumentException>(() =>
            new Temperatura(-200));
    }

    [Fact]
    public void Umidade_DeveLancarExcecaoQuandoInvalida()
    {
        Assert.Throws<ArgumentException>(() =>
            new Umidade(150));
    }
}