using Demeter.Domain.Entities;
using Demeter.Domain.Interfaces;

namespace Demeter.Application.Services;


public class HortaService : IHortaAppService
{
    private readonly IHortaRepository _repository;

    // DIP: depende de abstração
    public HortaService(IHortaRepository repository)
    {
        _repository = repository;
    }

    // SRP: orquestra caso de uso
    public void CriarHorta(string nome, string descricao)
    {
        var horta = new Horta(nome, descricao);
        _repository.Salvar(horta);
    }

    public List<Horta> Listar()
    {
        return _repository.ListarTodos();
    }
}