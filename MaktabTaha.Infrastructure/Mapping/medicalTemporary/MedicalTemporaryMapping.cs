using MaktabTaha.Domain.Entites;
using MaktabTaha.Domain.Entites.BaseEntities.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaktabTaha.Infrastructure.Mapping.medicalTemporary
{
    public class MedicalTemporaryMapping : IEntityTypeConfiguration<MedicalTemporary>
    {
        public void Configure(EntityTypeBuilder<MedicalTemporary> builder)
        {
            builder.HasKey(x => x.Id);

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

            builder.Property(x => x.ApproveDate)
                .HasColumnType("varchar(10)")
                .HasMaxLength(10);

            builder.Property(x => x.CaseNumber);
            builder.HasOne(x => x.Case)
                .WithMany()
                .HasForeignKey(x => x.CaseNumber)
                .HasPrincipalKey(x => x.CaseNumber)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.MoneyAmount);
            builder.Property(x => x.PatientNationalCode).HasMaxLength(10);

            builder.Property(x => x.MedicalCostTypesId);
            builder.HasOne(x => x.MedicalCostTypes)
                .WithMany()
                .HasForeignKey(x => x.MedicalCostTypesId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.MedicalTemporaryStatus)
                .HasConversion(
                     v => v == ActiveStatusEnum.Active ? "فعال" : "غیرفعال",
                     v => v == "فعال"
                            ? ActiveStatusEnum.Active
                            : ActiveStatusEnum.NotActive
                            );

            builder.Property(x => x.NotActiveReason).HasMaxLength(200);

            builder.Property(x => x.MedicalTemporaryPayStatus)
                .HasConversion(
                     v => v == PayStatusEnum.Paid ? "پرداخت شده" : "منتظر پرداخت",
                     v => v == "پرداخت شده"
                            ? PayStatusEnum.Paid
                            : PayStatusEnum.WaitingPayment
                            );



            builder.Property(x => x.BankCheck).HasMaxLength(16);
            builder.Property(x => x.PeygiriNumber).HasMaxLength(20);

            builder.Property(x => x.PayDate)
                .HasColumnType("varchar(10)")
                .HasMaxLength(10);

            builder.Property(x => x.PayDescription).HasMaxLength(250);

            builder.Property(x => x.PayerId);
            builder.HasOne(x => x.Payer)
                .WithMany()
                .HasForeignKey(x => x.PayerId)
                .OnDelete(DeleteBehavior.NoAction);

        }
    }
}
