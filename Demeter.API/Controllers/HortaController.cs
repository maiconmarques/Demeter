using Demeter.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Demeter.API.Controllers;

[ApiController]
[Route("api/hortas")]
public class HortaController : ControllerBase
{

    private readonly IHortaAppService _service;

    public HortaController(IHortaAppService service)
    {
        _service = service;
    }

    [HttpPost]
    public IActionResult Criar(string nome, string descricao)
    {
        _service.CriarHorta(nome, descricao);
        return Ok("Horta criada com sucesso");
    }

    [HttpGet]
    public IActionResult Listar()
    {
        return Ok(_service.Listar());
    }
}