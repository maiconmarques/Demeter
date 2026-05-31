using Demeter.Application.Services;
using Demeter.Domain.Entities;
using Demeter.Domain.Interfaces;
using Moq;
using Xunit;

namespace Demeter.Tests.Application;

public class HortaServiceTests
{
    private readonly Mock<IHortaRepository> _repoMock;
    private readonly HortaService _service;

    public HortaServiceTests()
    {
        _repoMock = new Mock<IHortaRepository>();
        _service = new HortaService(_repoMock.Object);
    }

    [Fact]
    public void CriarHorta_DeveSalvarNoRepositorio()
    {
        _service.CriarHorta("Horta 1", "Descricao");

        _repoMock.Verify(r => r.Salvar(It.IsAny<Horta>()), Times.Once);
    }

    [Fact]
    public void Listar_DeveRetornarLista()
    {
        _repoMock.Setup(r => r.ListarTodos())
            .Returns(new List<Horta> { new Horta("A", "B") });

        var resultado = _service.Listar();

        Assert.Single(resultado);
    }
}