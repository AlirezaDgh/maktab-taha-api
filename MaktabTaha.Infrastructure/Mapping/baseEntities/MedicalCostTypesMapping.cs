using MaktabTaha.Domain.Entites.BaseEntities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaktabTaha.Infrastructure.Mapping.baseEntities
{
    public class MedicalCostTypesMapping : IEntityTypeConfiguration<MedicalCostTypes>
    {
        public void Configure(EntityTypeBuilder<MedicalCostTypes> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.MedicalCostTypesName).HasMaxLength(20);
        }
    }
}
