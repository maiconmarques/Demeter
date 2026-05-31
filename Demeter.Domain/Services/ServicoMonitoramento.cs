using Demeter.Domain.Entities;

namespace Demeter.Domain.Services;

public class ServicoMonitoramento
{
    // SRP: apenas leitura de sensores

    public double ObterLeitura(Sensor sensor)
    {
        return sensor.LerValor();
    }

    public bool SensorAtivo(Sensor sensor)
    {
        return sensor.Ativo;
    }
}