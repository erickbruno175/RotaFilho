using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RotaFilho.Entity
{
    public class Filho
    {
        public int Id { get; set; }

        [Required(ErrorMessage ="Nome Obrigatorio")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "Data de Nascimento  Obrigatorio")]

        [DataType(DataType.Date)]
        public DateTime? DataNascimento { get; set; }

        [ScaffoldColumn(false)]
        public string CodigoAtivacao { get; set; } = string.Empty;

        public string? Foto { get; set; }

        [NotMapped]
        public IFormFile? FotoUpload { get; set; } // ← AQUI


        [Required(ErrorMessage = "E-mail Obrigatorio")]
        [EmailAddress (ErrorMessage = "E-mail Invalido")]
        public string Email { get; set; }

        [ForeignKey("ResponsavelId")]
        public int ResponsavelId { get; set; }

        [ValidateNever]
        public Usuario? Responsavel { get; set; }

        public List<Dispositivo> Dispositivos { get; set; } = new List<Dispositivo>();
    }
}
