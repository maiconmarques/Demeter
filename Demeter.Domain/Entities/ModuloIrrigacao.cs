namespace Demeter.Domain.Entities;

public class ModuloIrrigacao
{
    public Guid Id { get; private set; }

    public string Nome { get; private set; }

    public bool Ativo { get; private set; }

    public ModuloIrrigacao(string nome)
    {
        Id = Guid.NewGuid();
        Nome = nome;
        Ativo = false;
    }

    public void Ativar()
    {
        Ativo = true;
    }

    public void Desativar()
    {
        Ativo = false;
    }
}