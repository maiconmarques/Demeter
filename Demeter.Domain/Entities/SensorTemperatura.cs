namespace Demeter.Domain.Entities;

public class SensorTemperatura : Sensor
{
    public SensorTemperatura(string nome) : base(nome) { }

    public override double LerValor()
    {
        return 22;
    }
}