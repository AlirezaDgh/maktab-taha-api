using MaktabTaha.Domain.Common;
using MaktabTaha.Domain.Entites.BaseEntities;
using MaktabTaha.Domain.Entites.BaseEntities.Enums;

namespace MaktabTaha.Domain.Entites
{
    // مستمری درمان
    public class MedicalPension : BaseEntity<int>
    {
        // شماره درمان همان Id در BaseEntity است

        public int? TasvibId { get; set; }
        public Tasvib? Tasvib { get; set; }
        public int? OnvaniPageId { get; set; }
        public OnvaniPage? OnvaniPage { get; set; }
        public string ApproveDate { get; set; } // تاریخ تصویب
        public string CaseNumber { get; set; }
        public Case Case { get; set; }

        public int? MedicalCostTypesId { get; set; }
        public MedicalCostTypes? MedicalCostTypes { get; set; }


        public decimal MonthlyMoneyAmount { get; set; }
        public string StartDate { get; set; }
        public string FinishDate { get; set; }
        public ActiveStatusEnum MedicalPensionStatus { get; set; }
        public string? NotActiveReason { get; set; }
    }
}
