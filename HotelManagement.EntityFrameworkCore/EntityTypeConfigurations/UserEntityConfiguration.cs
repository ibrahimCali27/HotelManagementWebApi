using HotelManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelManagement.EntityFrameworkCore.EntityTypeConfigurations
{
    public class UserEntityConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("User");

            builder.HasKey(x => x.Id);

            builder.Property(x=>x.FullName).HasMaxLength(256).IsRequired();

            builder.HasIndex(x => x.Email).IsUnique();

            builder.Property(x=>x.Surname).HasMaxLength(256).IsRequired();

            builder.Property(x=>x.PasswordHash).IsRequired();
            
            builder.Property(x => x.Roles).HasConversion<int>();

            builder.HasMany(x => x.Transaction).WithOne(x => x.User).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.NoAction);
            builder.HasMany(x => x.Hotel).WithOne(x => x.User).HasForeignKey(x => x.OwnerId).OnDelete(DeleteBehavior.NoAction);
            builder.HasMany(x => x.Reservation).WithOne(x => x.User).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.NoAction);
            builder.HasMany(x => x.Comments).WithOne(x => x.User).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
