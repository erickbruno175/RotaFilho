namespace RotaFilho.Entity
{
    public class StatusDispositivo
    {
        public int Id { get; set; }

        public int DispositivoId { get; set; }
        public Dispositivo Dispositivo { get; set; }

        public int NivelBateria { get; set; } // %
        public bool Carregando { get; set; }

        public bool Online { get; set; }

        public DateTime UltimaAtualizacao { get; set; } = DateTime.UtcNow;
    }
}