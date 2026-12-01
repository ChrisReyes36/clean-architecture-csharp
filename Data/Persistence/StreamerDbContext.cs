using Domain;
using Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence
{
    public class StreamerDbContext(DbContextOptions<StreamerDbContext> options) : DbContext(options)
    {
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer(
        //        "Server=localhost,1433;Database=Streamer;User Id=sa;Password=P4Ssw0rd_2026!;TrustServerCertificate=True")
        //    .LogTo(Console.WriteLine, [DbLoggerCategory.Database.Command.Name], Microsoft.Extensions.Logging.LogLevel.Information)
        //    .EnableSensitiveDataLogging();
        //}

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            foreach (var entry in ChangeTracker.Entries<BaseDomainModel>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedDate = DateTime.UtcNow;
                        entry.Entity.CreatedBy = "system";
                        break;

                    case EntityState.Modified:
                        entry.Entity.LastModifiedDate = DateTime.UtcNow;
                        entry.Entity.LastModifiedBy = "system";
                        break;

                }
            }

            return base.SaveChangesAsync(cancellationToken);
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
