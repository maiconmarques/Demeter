namespace Demeter.Domain.ValueObjects;

public class Temperatura
{
    public double Valor { get; }

    public Temperatura(double valor)
    {
        if (valor < -100 || valor > 100)
        {
           throw new ArgumentException("Temperatura inválida");
        }

        Valor = valor;
    }
}