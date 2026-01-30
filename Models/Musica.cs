namespace MusicaRanking.Models
{
    public class Musica
    {
        public int MusicaId { get; set; }
        public string Nome { get; set; }
        public string Duracao { get; set; }


        public int ArtistaId { get; set; }
        public Artista Artista { get; set; }
    }
}
