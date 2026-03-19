using System.ComponentModel.DataAnnotations;

namespace RotaFilho.Entity
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Nome Obrigatorio")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "Email Obrigatorio")]
        [EmailAddress(ErrorMessage = "Email Invalido")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Senha Obrigatorio")]
        public string Senha { get; set; }

        public DateTime DataCriacao { get; set; } = DateTime.Now;

        public List<Filho> Filhos { get; set; } = new List<Filho>();


    }
}
