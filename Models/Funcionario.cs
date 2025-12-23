using
System.ComponentModel.DataAnnotations;
using
System.ComponentModel.DataAnnotations.Schema;

namespace ApiEmpresas.Models
{
    public class Funcionario
    {
        public int Id {get; set; }

        [Required]
        [StringLength(100)]
        public string Nome {get; set; }

        [Range(0, double.MaxValue)]
        public decimal Salario {get; set; }

        [ForeignKey("Empresa")]
        public int EmpresaId {get; set; }
        
        public Empresa Empresa {get; set;}

    }
}