using Demeter.Domain.Entities;

namespace Demeter.Domain.Interfaces;

public interface IUsuarioRepository
{
    void Salvar(Usuario usuario);

    Usuario BuscarPorId(Guid id);
}