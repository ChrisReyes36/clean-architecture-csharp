using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Configurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<IdentityRole>
    {
        public void Configure(EntityTypeBuilder<IdentityRole> builder)
        {
            builder.HasData(
                new IdentityRole
                {
                    Id = "61a80c5c-1ec3-4078-a630-cf0e6a36ac15",
                    ConcurrencyStamp = "b904e5da-1cd7-495e-b8a2-6a6474952f0c",
                    Name = "Administrator",
                    NormalizedName = "ADMINISTRATOR"
                },
                new IdentityRole
                {
                    Id = "ad318d0f-0afe-49a9-9b4b-bc742ad0a4d8",
                    ConcurrencyStamp = "3b999580-8a62-4d3e-b385-409dceba47cc",
                    Name = "Operator",
                    NormalizedName = "OPERATOR"
                }
            );
        }
    }
}
