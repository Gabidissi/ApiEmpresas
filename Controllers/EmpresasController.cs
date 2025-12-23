using ApiEmpresas.DTOs;
using ApiEmpresas.Models;
using ApiEmpresas.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiEmpresas.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmpresasController : ControllerBase
    {
        private readonly IEmpresaService _service;

        public EmpresasController(IEmpresaService service)
        {
            _service = service;
        }
        [HttpGet]      // Retorna todas as empresas
        public IActionResult Get() => Ok(_service.GetAll());

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var empresa = _service.GetById(id);
            if (empresa == null) return NotFound("Esta empresa não foi encontrada");
            return Ok(empresa);
        }

        [HttpPost]         // Cria uma nova empresa
        public IActionResult Post(EmpresaDto dto)
        {
            var empresa = new Empresa
            {
                Nome = dto.Nome,
                Cnpj = dto.Cnpj
            };
            return Created("", _service.Create(empresa));
        }
        
        [HttpPut("{id}")]         // Atualiza empresa existente
        public IActionResult Put(int id, EmpresaDto dto)
        {
            _service.Update(id, new Empresa { Nome = dto.Nome, Cnpj = dto.Cnpj });
            return NoContent();
        }

        [HttpDelete("{id}")]         // Deleta empresa pelo ID
        public IActionResult Delete(int id)
        {
            _service.Delete(id);
            return NoContent();
        }
    }
}