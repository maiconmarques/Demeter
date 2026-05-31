using Demeter.Domain.Entities;

namespace Demeter.Application.Services;

public interface IHortaAppService
{
    void CriarHorta(string nome, string descricao);
    List<Horta> Listar();
}
