namespace Demeter.Domain.Entities;

public abstract class Sensor
{
    public Guid Id { get; protected set; }
    public string Nome { get; protected set; }
    public bool Ativo { get; protected set; }

    protected Sensor(string nome)
    {
        Id = Guid.NewGuid();
        Nome = nome;
        Ativo = true;
    }

    public abstract double LerValor();

    public void Desativar()
    {
        Ativo = false;
    }
}