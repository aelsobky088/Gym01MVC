using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym01
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(s => s.CreatedAt)
                   .HasDefaultValueSql("GetDate()");

            builder.ToTable(s =>
            {
                s.HasCheckConstraint("CK_Capacity","Capacity Between 1 And 25");

                s.HasCheckConstraint("CK_EndDate","EndDate > StartDate");
            }
            );
        }
    }
}
