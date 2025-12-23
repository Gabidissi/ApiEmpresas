using ApiEmpresas.DTOs;
using ApiEmpresas.Models;
using ApiEmpresas.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiEmpresas.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FuncionariosController : ControllerBase
    {
        private readonly IFuncionarioService _service;

        public FuncionariosController(IFuncionarioService service)
        {
            _service = service;
        }

        [HttpGet]         // Retorna todos os funcionários
        public IActionResult Get() => Ok(_service.GetAll());

        [HttpGet("{id}")]         // Retorna funcionário pelo ID
        public IActionResult GetById(int id)
        {
            var funcionario = _service.GetById(id);
            if (funcionario == null) return NotFound("O funcionário não foi encontrada");
            return Ok(funcionario);
        }

        [HttpPost]         // Cria um novo funcionário
        public IActionResult Post(FuncionarioDto dto)
        {
            var funcionario = new Funcionario
            {
                Nome = dto.Nome,
                Salario = dto.Salario,
                EmpresaId = dto.EmpresaId
            };
            return Created("", _service.Create(funcionario));
        }
        
        [HttpPut("{id}")]         // Atualiza funcionário existente
        public IActionResult Put(int id, FuncionarioDto dto)
        {
            _service.Update(id, new Funcionario { Nome = dto.Nome, Salario = dto.Salario, EmpresaId = dto.EmpresaId });
            return NoContent();
        }

        [HttpDelete("{id}")]         // Deleta funcionário pelo ID
        public IActionResult Delete(int id)
        {
            _service.Delete(id);
            return NoContent();
        }
    }
}