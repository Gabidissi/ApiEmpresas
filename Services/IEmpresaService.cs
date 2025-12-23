using ApiEmpresas.Models;

namespace ApiEmpresas.Services
{
    public interface IEmpresaService
    {
        IEnumerable<Empresa> GetAll();
        Empresa GetById(int id);
        Empresa Create(Empresa empresa);
        void Update(int id, Empresa empresa);
        void Delete(int id);
    }
}