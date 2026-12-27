using MaktabTaha.Domain.Entites.BaseEntities.Enums;

namespace MaktabTaha.Application.DTO_s.medicalPension.Single
{
    public class SingleMedicalPensionDTO
    {
        public int? TasvibId { get; set; }
        public int? OnvaniPageId { get; set; }
        public string ApproveDate { get; set; } // تاریخ تصویب
        public string CaseNumber { get; set; }
        public decimal MonthlyMoneyAmount { get; set; }
        public string StartDate { get; set; }
        public string FinishDate { get; set; }
        public string MedicalPensionStatus { get; set; }
        public string? NotActiveReason { get; set; }
        public int? MedicalCostTypesId { get; set; }
        public string? MedicalCostTypesName { get; set; }
    }
}
