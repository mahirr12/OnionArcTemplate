
using MHS.OnionArcTemplate.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MHS.OnionArcTemplate.Persistence.Configurations
{
  
    public class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
{
    public void Configure(EntityTypeBuilder<AppUser> builder)
    {
        // Primary Key təyin edilir
        builder.HasKey(u => u.Id);

        // Email və UserName tənzimlənir
        builder.Property(u => u.UserName)
               .IsRequired()
               .HasMaxLength(50);

        builder.Property(u => u.Email)
               .IsRequired()
               .HasMaxLength(100);

     


    }
}
}
