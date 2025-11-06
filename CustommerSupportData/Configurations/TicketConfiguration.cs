using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CustomerSupport.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CustommerSupportData.Configurations
{
    public class TicketConfiguration: IEntityTypeConfiguration<Ticket>
    {
        public void Configure(EntityTypeBuilder<Ticket> builder)
        {
            builder.ToTable("Tickets");
            builder.HasKey(t => t.Id);
            builder.Property(t => t.Title).HasMaxLength(250).IsRequired();
            builder.Property(t => t.Description).HasMaxLength(2000);
            builder.HasOne(t => t.CreatedBy)
                   .WithMany(u => u.Tickets)
                   .HasForeignKey(t => t.CreatedById)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
