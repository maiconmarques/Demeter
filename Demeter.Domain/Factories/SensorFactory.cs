using Demeter.Domain.Entities;

namespace Demeter.Domain.Factories;

public class SensorFactory
{
    public Sensor CriarUmidade(string nome)
        => new SensorUmidade(nome);

    public Sensor CriarTemperatura(string nome)
        => new SensorTemperatura(nome);

    public Sensor CriarLuminosidade(string nome)
        => new SensorLuminosidade(nome);
}