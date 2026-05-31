using Demeter.Domain.Entities;
using Demeter.Domain.Interfaces;
using Demeter.Infrastructure.Data;

namespace Demeter.Infrastructure.Repositories;

public class HortaRepository : IHortaRepository
{
    private readonly DemeterDbContext _context;

    public HortaRepository(DemeterDbContext context)
    {
        _context = context;
    }

    public void Salvar(Horta horta)
    {
        _context.Hortas.Add(horta);
        _context.SaveChanges();
    }

    public Horta BuscarPorId(Guid id)
    {
        return _context.Hortas.Find(id)
            ?? throw new Exception("Horta não encontrada.");
    }

    public List<Horta> ListarTodos()
    {
        return _context.Hortas.ToList();
    }
}