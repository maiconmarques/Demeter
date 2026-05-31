using Demeter.Application.Services;
using Demeter.Domain.Entities;
using Demeter.Domain.Interfaces;
using Moq;
using Xunit;
using Demeter.Domain.Services;

namespace Demeter.Tests.Services;

public class ServicoIrrigacaoTests
{
    private readonly ServicoIrrigacao _service;

    public ServicoIrrigacaoTests()
    {
        _service = new ServicoIrrigacao();
    }

    [Fact]
    public void DeveIrrigar_QuandoUmidadeAbaixoDe40_RetornaTrue()
    {
        var resultado = _service.DeveIrrigar(30);

        Assert.True(resultado);
    }

    [Fact]
    public void NaoDeveIrrigar_QuandoUmidadeAlta_RetornaFalse()
    {
        var resultado = _service.DeveIrrigar(70);

        Assert.False(resultado);
    }
}