using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using CustomerSupport.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CustommerSupportData.Configurations
{
    public class AttachmentConfiguration : IEntityTypeConfiguration<Attachments>
    {
        public void Configure(EntityTypeBuilder<Attachments> builder)
        {
            builder.ToTable("Attachments");
            builder.HasKey(a => a.Id);
            builder.Property(a => a.FileName).IsRequired();
            builder.Property(a => a.Url).IsRequired();
            builder.HasOne(a => a.Message).WithMany().HasForeignKey(a => a.MessageId);
        }
    }
}
