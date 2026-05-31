namespace Demeter.Domain.Entities;

public class SensorLuminosidade : Sensor
{
    public SensorLuminosidade(string nome) : base(nome) { }

    public override double LerValor()
    {
        return 800;
    }
}