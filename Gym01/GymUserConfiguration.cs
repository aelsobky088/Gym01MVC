using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym01
{
    public class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(g => g.Name)
                   .HasColumnType("varchar")
                   .HasMaxLength(50);

            builder.Property(g => g.Phone)
                   .HasColumnType("varchar")
                   .HasMaxLength(11);

            builder.HasIndex(g => g.Email)
                   .IsUnique();

            builder.HasIndex(g => g.Phone)
                   .IsUnique();

            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint("CK_Email","[Email] Like '_%@_%._%'");

                tb.HasCheckConstraint("CK_GymUser_Phone",@"LEN(Phone) = 11 And
                  (Phone Like '010%' Or Phone Like '011%' Or Phone Like '012%' Or Phone Like '015%')"
                );
            });

            builder.ComplexProperty(g => g.Address);
        }
    }
}
