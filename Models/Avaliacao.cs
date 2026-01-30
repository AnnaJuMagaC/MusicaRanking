namespace MusicaRanking.Models
{
    public class Avaliacao
    {
        public int AvaliacaoId { get; set; }
        public int Nota { get; set; }
        public DateTime DataAvaliacao { get; set; }

        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; }

        public int MusicaId { get; set; }
        public Musica Musica { get; set; }
    }
}
