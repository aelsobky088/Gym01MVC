using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym01
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(p => p.CreatedAt)
                   .HasDefaultValueSql("GetDate()");

            builder.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_DurationDays",
                    "DurationDays Between 1 AND 365");

            });

        }
    }
}
