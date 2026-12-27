using MaktabTaha.Domain.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaktabTaha.Infrastructure.Mapping.caseDonorHelpsOnvani
{
    public class CaseDonorHelpsOnvaniMapping : IEntityTypeConfiguration<CaseDonorHelpsOnvani>
    {
        public void Configure(EntityTypeBuilder<CaseDonorHelpsOnvani> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.OnvaniPageId);
            builder.HasOne(x => x.OnvaniPage)
                .WithMany(x => x.CaseDonorHelpsOnvani)
                .HasForeignKey(x => x.OnvaniPageId)
                .OnDelete(DeleteBehavior.NoAction);


            builder.Property(x => x.CaseNumber);
            builder.HasOne(x => x.Case)
                .WithMany()
                .HasForeignKey(x => x.CaseNumber)
                .HasPrincipalKey(x => x.CaseNumber)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.RequestTypeId);
            builder.HasOne(x => x.RequestType)
                .WithMany()
                .HasForeignKey(x => x.RequestTypeId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.MoneyAmount);

            builder.Property(x => x.DonorId);
            builder.HasOne(x => x.Donor)
                .WithMany()
                .HasForeignKey(x => x.DonorId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Property(x => x.MedicalCostTypesId);
            builder.HasOne(x => x.MedicalCostTypes)
                .WithMany()
                .HasForeignKey(x => x.MedicalCostTypesId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.FromDate).HasColumnType("Date");
            builder.Property(x => x.ToDate).HasColumnType("Date");
        }
    }
}
