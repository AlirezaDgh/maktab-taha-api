using MaktabTaha.Domain.Common;

namespace MaktabTaha.Domain.Entites.BaseEntities
{
    // جدول نوع هزینه درمان، مربوط به مستمری درمان و درمان مقطعی میباشد
    public class MedicalCostTypes : BaseEntity<int>
    {
        public string MedicalCostTypesName { get; set; }
    }
}
