namespace Demeter.Domain.Entities;

public class LeituraSensor
{
    public Guid Id { get; private set; }

    public Guid SensorId { get; private set; }

    public double Valor { get; private set; }

    public DateTime DataLeitura { get; private set; }

    public LeituraSensor(Guid sensorId, double valor)
    {
        Id = Guid.NewGuid();
        SensorId = sensorId;
        Valor = valor;
        DataLeitura = DateTime.UtcNow;
    }
}