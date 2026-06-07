using System.ComponentModel.DataAnnotations;
using TaskApp.Models;

namespace TaskApp.Dtos
{
    public class CreateTaskDto
    {
        [Required(ErrorMessage = "O título é obrigatório.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "O título deve ter entre 3 e 100 caracteres.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "A descrição é obrigatória.")]
        [StringLength(1000, ErrorMessage = "A descrição não pode exceder 1000 caracteres.")]
        public string Desc { get; set; } = string.Empty;

        [Required(ErrorMessage = "A prioridade é obrigatória.")]
        [EnumDataType(typeof(PriorityLevel), ErrorMessage = "Prioridade inválida.")]
        public PriorityLevel PriorityLevel { get; set; }

        [Required(ErrorMessage = "A data de vencimento é obrigatória.")]
        public DateTime DueDate { get; set; }

        
         

    }
}
