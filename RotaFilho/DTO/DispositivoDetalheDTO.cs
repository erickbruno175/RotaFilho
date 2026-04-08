namespace RotaFilho.DTO
{
    public class DispositivoDetalheDTO
    {

        public string NomeDispositivo { get; set; }
        public string Modelo { get; set; }
        public bool Ativo { get; set; }
        public DateTime DataCadastro { get; set; }

        public string NomeFilho { get; set; }
    }
}
