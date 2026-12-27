using MaktabTaha.Domain.Entites;
using MaktabTaha.Domain.Entites.BaseEntities.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaktabTaha.Infrastructure.Mapping.medicalPension
{
    public class MedicalPensionMapping : IEntityTypeConfiguration<MedicalPension>
    {
        public void Configure(EntityTypeBuilder<MedicalPension> builder)
        {
            builder.HasKey(x => x.Id);


            builder.Property(x => x.ApproveDate)
                .HasColumnType("varchar(10)")
                .HasMaxLength(10);

            builder.Property(x => x.TasvibId);
            builder.HasOne(x => x.Tasvib)
                .WithMany()
                .HasForeignKey(x => x.TasvibId)
                .OnDelete(DeleteBehavior.NoAction);


            builder.Property(x => x.OnvaniPageId);
            builder.HasOne(x => x.OnvaniPage)
                .WithMany()
                .HasForeignKey(x => x.OnvaniPageId)
                .OnDelete(DeleteBehavior.NoAction);


            builder.Property(x => x.CaseNumber);
            builder.HasOne(x => x.Case)
                .WithMany()
                .HasForeignKey(x => x.CaseNumber)
                .HasPrincipalKey(x => x.CaseNumber)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.MonthlyMoneyAmount);

            builder.Property(x => x.StartDate)
                .HasColumnType("varchar(10)")
                .HasMaxLength(10);

            builder.Property(x => x.FinishDate)
                .HasColumnType("varchar(10)")
                .HasMaxLength(10);

            builder.Property(x => x.MedicalPensionStatus)
                .HasConversion(
                     v => v == ActiveStatusEnum.Active ? "فعال" : "غیرفعال",
                     v => v == "فعال"
                            ? ActiveStatusEnum.Active
                            : ActiveStatusEnum.NotActive
                            );

            builder.Property(x => x.NotActiveReason).HasMaxLength(200);

            builder.Property(x => x.MedicalCostTypesId);
            builder.HasOne(x => x.MedicalCostTypes)
                .WithMany()
                .HasForeignKey(x => x.MedicalCostTypesId)
                .OnDelete(DeleteBehavior.Cascade);


        }
    }
}
