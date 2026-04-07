using System.ComponentModel.DataAnnotations.Schema;

namespace RotaFilho.Entity
{
    public class Dispositivo
    {
        public int Id { get; set; }

        public string NomeDispositivo { get; set; }

        public string Modelo { get; set; }

        public bool Ativo { get; set; } = true;

        public DateTime DataCadastro { get; set; } = DateTime.Now;



        [ForeignKey("FilhoId")]
        public int FilhoId { get; set; }

        public Filho Filho { get; set; }

        public List<HistoricoLocalizacao> Localizacoes { get; set; }
    }
}
