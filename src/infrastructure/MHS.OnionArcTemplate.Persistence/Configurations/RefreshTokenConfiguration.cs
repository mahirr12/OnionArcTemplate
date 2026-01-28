
using MHS.OnionArcTemplate.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MHS.OnionArcTemplate.Persistence.Configurations
{
  
    public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            // Primary Key
            builder.HasKey(rt => rt.Id);

            // Token dəyəri
            builder.Property(rt => rt.Token)
                   .IsRequired()
                   .HasMaxLength(200);

            // Tarixlər
            builder.Property(rt => rt.Created)
                   .IsRequired();

            builder.Property(rt => rt.Expires)
                   .IsRequired();

            builder.Property(rt => rt.Revoked)
                   .IsRequired(false);

            // Unique indeks: eyni token bir dəfə ola bilər
            builder.HasIndex(rt => rt.Token)
                   .IsUnique();

            // Foreign key: RefreshToken ↔ AppUser (one-to-many)
            builder.HasOne(rt => rt.User)
                   .WithMany(u => u.RefreshTokens)
                   .HasForeignKey(rt => rt.UserId)
                   .OnDelete(DeleteBehavior.Cascade); // User silinərsə tokenlər də silinsin
        }
    }
}
