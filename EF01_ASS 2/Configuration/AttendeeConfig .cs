using EF01_ASS_2.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF01_ASS_2.Configuration
{
    internal class AttendeeConfig : IEntityTypeConfiguration<Attendee>
    {
        public void Configure(EntityTypeBuilder<Attendee> builder)
        {
            builder.HasOne(a => a.Badge)
                   .WithOne(b => b.Attendee)
                   .HasForeignKey<Badge>(b => b.AttendeeId);
        }
    }
}
