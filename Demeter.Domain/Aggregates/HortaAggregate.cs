using Demeter.Domain.Entities;

namespace Demeter.Domain.Aggregates;

public class HortaAggregate
{
    public Horta Horta { get; private set; }

    private readonly List<Sensor> _sensores;

    public IReadOnlyCollection<Sensor> Sensores => _sensores;

    public HortaAggregate(Horta horta)
    {
        Horta = horta;
        _sensores = new List<Sensor>();
    }

    public void AdicionarSensor(Sensor sensor)
    {
        _sensores.Add(sensor);
        Horta.AdicionarSensor(sensor);
    }
}