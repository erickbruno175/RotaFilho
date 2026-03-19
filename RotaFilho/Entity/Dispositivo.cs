namespace RotaFilho.Entity
{
    public class Dispositivo
    {
        public int Id { get; set; }

        public string NomeDispositivo { get; set; }


        public string CodigoAtivacao { get; set; }

        public bool Ativo { get; set; }

        public DateTime DataCadastro { get; set; }

        public int FilhoId { get; set; }

        public Filho Filho { get; set; }

        public List<HistoricoLocalizacao> Localizacoes { get; set; }
    }
}
