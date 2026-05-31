using System;
using System.Collections.Generic;

namespace Demeter.Domain.Entities;

public class Horta
{
    private readonly List<Sensor> _sensores = new();

    public Guid Id { get; private set; }

    public string Nome { get; private set; }

    public string Descricao { get; private set; }

    public DateTime DataCriacao { get; private set; }

    public IReadOnlyCollection<Sensor> Sensores => _sensores;

    private Horta()
    {
        
    }

    public Horta(string nome, string descricao)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome da horta é obrigatório.");

        if (string.IsNullOrWhiteSpace(descricao))
            throw new ArgumentException("Descrição da horta é obrigatória.");

        Id = Guid.NewGuid();
        Nome = nome;
        Descricao = descricao;
        DataCriacao = DateTime.UtcNow;
    }

    public void AdicionarSensor(Sensor sensor)
    {
        if (sensor == null)
            throw new ArgumentNullException(nameof(sensor));

        _sensores.Add(sensor);
    }
}