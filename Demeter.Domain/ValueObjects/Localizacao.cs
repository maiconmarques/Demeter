namespace Demeter.Domain.ValueObjects;

public class Localizacao
{
    public string Cidade { get; }
    public string Estado { get; }

    public Localizacao(string cidade, string estado)
    {
        Cidade = cidade;
        Estado = estado;
    }
}