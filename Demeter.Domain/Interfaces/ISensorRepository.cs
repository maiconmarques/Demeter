using Demeter.Domain.Entities;

namespace Demeter.Domain.Interfaces;

public interface ISensorRepository
{
    void Salvar(Sensor sensor);

    Sensor BuscarPorId(Guid id);
}