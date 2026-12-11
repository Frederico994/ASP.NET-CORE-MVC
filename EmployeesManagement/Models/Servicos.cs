using System.ComponentModel.DataAnnotations;

namespace EmployeesManagement.Models
{
    public class Servico
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O Serviço é obrigatório.")]
        [StringLength(100, MinimumLength = 3)]
        public string Nome  { get; set; } = string.Empty;

        [Required(ErrorMessage = "O Valor da Hora é obrigatório.")]
        public int ValorHora { get; set; } = 0;

        public bool Ativo { get; set; } = true;
    }
}
