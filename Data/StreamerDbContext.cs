using Domain;
using Microsoft.EntityFrameworkCore;

namespace Data
{
    public class StreamerDbContext: DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=localhost,1433;Database=Streamer;User Id=sa;Password=P4Ssw0rd_2026!;TrustServerCertificate=True")
            .LogTo(Console.WriteLine, [DbLoggerCategory.Database.Command.Name], Microsoft.Extensions.Logging.LogLevel.Information)
            .EnableSensitiveDataLogging();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Utilizar cuando no se sigue la nomenclatura y se asigna un nombre personalizado
            modelBuilder.Entity<Streamer>()
                .HasMany(s => s.Videos)
                .WithOne(s => s.Streamer)
                .HasForeignKey(s => s.StreamerId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Video>()
                .HasMany(v => v.Actors)
                .WithMany(v => v.Videos)
                .UsingEntity<VideoActor>(va => va.HasKey(r => new { r.ActorId, r.VideoId }));
        }

        public DbSet<Streamer>? Streamers { get; set; }
        public DbSet<Video>? Videos { get; set; }
        public DbSet<Actor>? Actors { get; set; }
        public DbSet<Director>? Directors { get; set; }
    }
}
