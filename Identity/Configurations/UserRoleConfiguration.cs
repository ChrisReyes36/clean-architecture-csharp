using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Configurations
{
    public class UserRoleConfiguration : IEntityTypeConfiguration<IdentityUserRole<string>>
    {
        public void Configure(EntityTypeBuilder<IdentityUserRole<string>> builder)
        {
            builder.HasData(
                new IdentityUserRole<string>
                {
                    RoleId = "61a80c5c-1ec3-4078-a630-cf0e6a36ac15",
                    UserId = "5135d613-e860-4986-a7db-65522c0dfeca"
                },
                new IdentityUserRole<string>
                {
                    RoleId = "ad318d0f-0afe-49a9-9b4b-bc742ad0a4d8",
                    UserId = "d170afad-3571-406b-97fc-1cffec2c4610"
                }
            );
        }
    }
}
