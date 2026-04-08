namespace RotaFilho.Entity
{
    public class LocalizacaoAtual
    {
        public int Id { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public DateTime DataRegistro { get; set; } = DateTime.UtcNow;
        public int DispositivoId { get; set; }
        public Dispositivo Dispositivo { get; set; }
    }
}
