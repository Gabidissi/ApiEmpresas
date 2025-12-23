using ApiEmpresas.Models;

namespace ApiEmpresas.Services
{
    public interface IFuncionarioService
    {
        IEnumerable<Funcionario> GetAll();
        Funcionario GetById(int id);
        Funcionario Create(Funcionario funcionario);
        void Update(int id, Funcionario funcionario);
        void Delete(int id);
    }
}