using Identity.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            // HasData necesita valores estáticos: si alguno cambia en cada ejecución (hash con salt aleatorio,
            // Guid.NewGuid() en ConcurrencyStamp/SecurityStamp), EF lanza PendingModelChangesWarning.
            // Los PasswordHash son PasswordHasher<ApplicationUser>.HashPassword de las contraseñas:
            //   areyes  -> Adm1n2026$
            //   dmerlos -> Cl13nt2026$
            builder.HasData(
                new ApplicationUser
                {
                    Id = "5135d613-e860-4986-a7db-65522c0dfeca",
                    Email = "admin@localhost.com",
                    NormalizedEmail = "admin@localhost.com",
                    Name = "Alberto",
                    Lastname = "Reyes",
                    UserName = "areyes",
                    NormalizedUserName = "areyes",
                    PasswordHash = "AQAAAAIAAYagAAAAEF302TvobAFmvFV6uPRrRlMn5vwhN/p14bX6Nn/hQCLzwuY2wLgtvhPEXkYLamn9VQ==",
                    ConcurrencyStamp = "bb764369-0954-4de4-a270-ea32d0c74a06",
                    SecurityStamp = "70d203ee-0736-4bc8-8f56-77a223701cb2",
                    EmailConfirmed = true
                },
                new ApplicationUser
                {
                    Id = "d170afad-3571-406b-97fc-1cffec2c4610",
                    Email = "client@localhost.com",
                    NormalizedEmail = "client@localhost.com",
                    Name = "Davis",
                    Lastname = "Merlos",
                    UserName = "dmerlos",
                    NormalizedUserName = "dmerlos",
                    PasswordHash = "AQAAAAIAAYagAAAAELIsOubYtobKHnRZNl4gMYG1dzvrXittvVgcUex775fn3axCgvLdHmNX57wGKYTsXw==",
                    ConcurrencyStamp = "c2026842-7b7b-4090-94d7-9ac46edff3b2",
                    SecurityStamp = "0be09cbc-c416-4ddf-a11b-e86ba8515a84",
                    EmailConfirmed = true
                }
            );
        }
    }
}
