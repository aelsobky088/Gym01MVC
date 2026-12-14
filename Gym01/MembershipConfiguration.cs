using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym01
{
    public class MembershipConfiguration : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {

            builder.Property(M => M.CreatedAt)
                   .HasDefaultValueSql("GetDate()");

            builder.HasOne(M => M.Plan)
                   .WithMany(P => P.Memberships)
                   .HasForeignKey(M => M.PlanId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
