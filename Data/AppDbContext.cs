using Microsoft.EntityFrameworkCore;
using ApiEmpresas.Models;

namespace ApiEmpresas.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Empresa> Empresas {get; set; }

        public DbSet<Funcionario> Funcionarios {get; set; }
        
    }
}