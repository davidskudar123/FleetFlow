using Fleet.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fleet.Infrastructure.Persistence.Configuration
{
    public class VehicleDocumentConfiguration : IEntityTypeConfiguration<VehicleDocument>
    {
        public void Configure(
            EntityTypeBuilder<VehicleDocument> builder)
        {
            builder.ToTable("VehicleDocuments");

            builder.HasKey(d => d.Id);

            builder.Property(d => d.VehicleId)
                .IsRequired();

            builder.Property(d => d.Type)
                .HasConversion<string>()
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(d => d.DocumentNumber)
                .HasMaxLength(100);

            builder.Property(d => d.IssueDate)
                .HasColumnType("date");

            builder.Property(d => d.ExpiryDate)
                .HasColumnType("date")
                .IsRequired();

            builder.HasIndex(d => d.ExpiryDate);

            builder.HasIndex(d => new
            {
                d.VehicleId,
                d.Type
            });
        }
    }
}
