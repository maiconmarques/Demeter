namespace Demeter.Domain.ValueObjects;

public class Umidade
{
    public double Valor { get; }

    public Umidade(double valor)
    {
        if (valor < 0 || valor > 100)
        {
            throw new ArgumentException("Umidade inválida");
        }

        Valor = valor;
    }
}