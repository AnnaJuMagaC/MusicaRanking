using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MusicaRanking.Models;

namespace MusicaRanking.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<MusicaRanking.Models.Artista> Artista { get; set; } = default!;
        public DbSet<MusicaRanking.Models.Avaliacao> Avaliacao { get; set; } = default!;
        public DbSet<MusicaRanking.Models.Musica> Musica { get; set; } = default!;
        public DbSet<MusicaRanking.Models.Usuario> Usuario { get; set; } = default!;
    }
}
