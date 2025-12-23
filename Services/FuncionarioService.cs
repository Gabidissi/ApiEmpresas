using ApiEmpresas.Data;
using ApiEmpresas.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiEmpresas.Services
{
    public class FuncionarioService : IFuncionarioService
    {
        private readonly AppDbContext _context;
        public FuncionarioService(AppDbContext context)
        {
            _context = context;
        }

        // Retorna todos os funcionários com a empresa associada
        public IEnumerable<Funcionario> GetAll()
        {
            return _context.Funcionarios.Include(f => f.Empresa).ToList();
        }


        // Retorna um funcionário específico pelo ID
        public Funcionario GetById(int id)
        {
            return _context.Funcionarios.Include(f => f.Empresa).FirstOrDefault(f => f.Id == id);
        }

        // Cria um novo funcionário, se a empresa existe
        public Funcionario Create(Funcionario funcionario)
        {
            var empresaExiste = _context.Empresas.Any(e => e.Id == funcionario.EmpresaId);
            if (!empresaExiste) throw new Exception("A empresa informada não existe");

            _context.Funcionarios.Add(funcionario);
            _context.SaveChanges();
            return funcionario;
        }

        // Atualiza um funcionário existente
        public void Update(int id, Funcionario funcionario)
        {
            var existente = GetById(id);
            if (existente == null) throw new Exception("Funcionário nãp encontrado");

            existente.Nome = funcionario.Nome;
            existente.Salario = funcionario.Salario;
            existente.EmpresaId = funcionario.EmpresaId;

            _context.SaveChanges();
        }

        // Deleta um funcionário pelo ID
        public void Delete(int id)
        {
            var funcionario = GetById(id);
            if (funcionario == null) throw new Exception("Funcionário não encontrado");

            _context.Funcionarios.Remove(funcionario);
            _context.SaveChanges();
        }
    }
}