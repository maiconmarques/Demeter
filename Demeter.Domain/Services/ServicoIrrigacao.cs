using Demeter.Domain.Interfaces;

namespace Demeter.Domain.Services;

public class ServicoIrrigacao : IServicoIrrigacao
{
    public bool DeveIrrigar(double umidade)
    {
        return umidade < 40;
    }
}