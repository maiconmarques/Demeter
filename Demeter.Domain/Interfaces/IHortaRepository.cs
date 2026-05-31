using Demeter.Domain.Entities;

namespace Demeter.Domain.Interfaces;

public interface IHortaRepository
{
    void Salvar(Horta horta);
    Horta BuscarPorId(Guid id);
    List<Horta> ListarTodos();
}