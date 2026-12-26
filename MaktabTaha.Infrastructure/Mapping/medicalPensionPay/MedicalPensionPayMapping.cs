using MaktabTaha.Domain.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaktabTaha.Infrastructure.Mapping.medicalPensionPay
{
    public class MedicalPensionPayMapping : IEntityTypeConfiguration<MedicalPensionPay>
    {
        public void Configure(EntityTypeBuilder<MedicalPensionPay> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.MedicalPensionId);
            builder.HasOne(x => x.MedicalPension)
                .WithMany()
                .HasForeignKey(x => x.MedicalPensionId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Property(x => x.PayDate)
                .HasColumnType("varchar(10)")
                .HasMaxLength(10);

            builder.Property(x => x.CaseNumber);
            builder.HasOne(x => x.Case)
                .WithMany()
                .HasForeignKey(x => x.CaseNumber)
                .HasPrincipalKey(x => x.CaseNumber)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.MonthlyMoneyAmount);
            builder.Property(x => x.Year);
            builder.Property(x => x.Month);
            builder.Property(x => x.Stage);
        }
    }
}
