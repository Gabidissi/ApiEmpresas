using ApiEmpresas.Data;
using ApiEmpresas.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiEmpresas.Services
{
    public class EmpresaService : IEmpresaService
    {
        private readonly AppDbContext _context;

        public EmpresaService(AppDbContext context)
        {
            _context = context;
        }

        // Retorna todas as empresas com seus funcionários
        public IEnumerable<Empresa> GetAll() => _context.Empresas.Include(e => e.Funcionarios).ToList();

         // Retorna uma empresa específica pelo ID
        public Empresa GetById(int id) => _context.Empresas.Include(e => e.Funcionarios).FirstOrDefault(e => e.Id == id);
        
        // Cria uma nova empresa
        public Empresa Create (Empresa empresa)
        {
            _context.Empresas.Add(empresa);
            _context.SaveChanges();
            return empresa;
        }

        // Atualiza os dados de uma empresa existente
        public void Update(int id, Empresa empresa)
        {
            var existente = GetById(id);
            if (existente == null) throw new Exception("Esta Empresa não foi encontrada");

            existente.Nome = empresa.Nome;
            existente.Cnpj = empresa.Cnpj;
            _context.SaveChanges();
        }

        // Deleta uma empresa pelo ID
        public void Delete(int id)
        {
            var empresa = GetById(id);
            if (empresa == null) throw new Exception("Esta Empresa não foi encontrada");

            _context.Empresas.Remove(empresa);
            _context.SaveChanges();
        }
    }
}