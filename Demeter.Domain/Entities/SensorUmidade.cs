namespace Demeter.Domain.Entities;

public class SensorUmidade : Sensor
{
    public SensorUmidade(string nome) : base(nome) { }

    public override double LerValor()
    {
        return 60;
    }
}