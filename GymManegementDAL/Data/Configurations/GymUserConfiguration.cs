using GymManegementDAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManegementDAL.Data.Configurations
{
    internal class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GYmUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(X => X.Name)
                .HasColumnType("varchar(50)")
                .HasMaxLength(50);
            builder.Property(X => X.Email)
                .HasColumnType("varchar(50)")
                .HasMaxLength(100);
            builder.ToTable(Tb =>
            {
                Tb.HasCheckConstraint("GymUserValidEmailCheck", "Email Like '_%@_%._%'");
                Tb.HasCheckConstraint("GymUserValidPhoneCheck", "Phone Like '01%' and Phone Not Like '%[^0-9]%'");
            });
            builder.HasIndex(X => X.Email)
                .IsUnique();
            builder.Property(X => X.Phone)
               .HasColumnType("varchar(50)")
               .HasMaxLength(11);
            builder.HasIndex(X => X.Phone)
                .IsUnique();
            builder.OwnsOne(X => X.Address, AddressBuilder =>
            {
                AddressBuilder.Property(X => X.Street)
                .HasColumnName("Street")
                .HasColumnType("varchar")
                .HasMaxLength(30);

                AddressBuilder.Property(X => X.City)
                .HasColumnName("City")
                .HasColumnType("varchar")
                .HasMaxLength(30);

                AddressBuilder.Property(X => X.BuildingNumber)
                .HasColumnName("BuildingNumber")
                .HasColumnType("int");
            });
        }
    }
}

