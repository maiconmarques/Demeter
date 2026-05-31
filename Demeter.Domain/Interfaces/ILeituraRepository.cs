using Demeter.Domain.Entities;

namespace Demeter.Domain.Interfaces;

public interface ILeituraRepository
{
    void Salvar(LeituraSensor leitura);

    List<LeituraSensor> BuscarPorSensor(Guid sensorId);
}