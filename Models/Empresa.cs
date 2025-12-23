using
System.ComponentModel.DataAnnotations;

namespace ApiEmpresas.Models
{
    public class Empresa
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nome {get; set; }

        [Required]
        [StringLength(14)]
        public string Cnpj {get; set; }

        public ICollection<Funcionario> Funcionarios { get; set; }

    }
}