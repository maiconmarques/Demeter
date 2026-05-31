using Demeter.Domain.Entities;
using Demeter.Infrastructure.Data;
using Demeter.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Demeter.Tests.Domain;

public class HortaRepositoryTests
{
    private DemeterDbContext GetDbContext()
    {
        var options = new DbContextOptionsBuilder<DemeterDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())            .Options;

        return new DemeterDbContext(options);
    }

    [Fact]
    public void Salvar_DeveAdicionarHorta()
    {
        var context = GetDbContext();
        var repo = new HortaRepository(context);

        var horta = new Horta("Teste", "Desc");

        repo.Salvar(horta);

        Assert.Single(context.Hortas);
    }
}