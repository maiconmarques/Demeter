using Demeter.Domain.Entities;
using Demeter.Infrastructure.Data;
using Demeter.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Demeter.Tests.Infrastructure;

public class HortaRepositoryTests
{
    private DemeterDbContext CriarContexto()
    {
        var options = new DbContextOptionsBuilder<DemeterDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new DemeterDbContext(options);
    }

    [Fact]
    public void Salvar_DevePersistirHorta()
    {
        using var context = CriarContexto();

        var repository = new HortaRepository(context);

        var horta = new Horta(
            "Horta Teste",
            "Descrição Teste"
        );

        repository.Salvar(horta);

        var resultado = context.Hortas.Find(horta.Id);

        Assert.NotNull(resultado);
        Assert.Equal("Horta Teste", resultado.Nome);
    }

    [Fact]
    public void BuscarPorId_DeveRetornarHorta_QuandoExistir()
    {
        using var context = CriarContexto();

        var horta = new Horta(
            "Horta A",
            "Descrição A"
        );

        context.Hortas.Add(horta);
        context.SaveChanges();

        var repository = new HortaRepository(context);

        var resultado = repository.BuscarPorId(horta.Id);

        Assert.NotNull(resultado);
        Assert.Equal(horta.Id, resultado.Id);
        Assert.Equal("Horta A", resultado.Nome);
    }

    [Fact]
    public void BuscarPorId_DeveLancarExcecao_QuandoNaoExistir()
    {
        using var context = CriarContexto();

        var repository = new HortaRepository(context);

        var ex = Assert.Throws<Exception>(() =>
            repository.BuscarPorId(Guid.NewGuid()));

        Assert.Equal("Horta não encontrada.", ex.Message);
    }

    [Fact]
    public void ListarTodos_DeveRetornarTodasAsHortas()
    {
        using var context = CriarContexto();

        context.Hortas.Add(
            new Horta("Horta 1", "Descrição 1"));

        context.Hortas.Add(
            new Horta("Horta 2", "Descrição 2"));

        context.Hortas.Add(
            new Horta("Horta 3", "Descrição 3"));

        context.SaveChanges();

        var repository = new HortaRepository(context);

        var resultado = repository.ListarTodos();

        Assert.NotNull(resultado);
        Assert.Equal(3, resultado.Count);
    }
}