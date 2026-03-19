using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RotaFilho.Entity
{
    public class Filho
    {
        public int Id { get; set; }

        public string Nome { get; set; }
        [DataType(DataType.Date)]
        public DateTime? DataNascimento { get; set; }

        [ScaffoldColumn(false)]

        public string CodigoAtivacao { get; set; } = string.Empty;

        public string? Foto { get; set; }

        [NotMapped]
        public IFormFile FotoUpload { get; set; } // ← AQUI


        public string Email { get; set; }

        [ForeignKey("ResponssavelId")]
        public int ResponsavelId { get; set; }
        public Usuario Responsavel { get; set; }

        public List<Dispositivo> Dispositivos { get; set; }
    }
}
