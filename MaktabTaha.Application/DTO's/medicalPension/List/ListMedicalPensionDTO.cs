using MaktabTaha.Domain.Entites.BaseEntities.Enums;

namespace MaktabTaha.Application.DTO_s.medicalPension.List
{
    public class ListMedicalPensionDTO
    {

        public string CaseNumber { get; set; }
        public string SupervisorFirstName { get; set; }
        public string SupervisorLastName { get; set; }
        public string SupervisorFullName { get; set; }
        public decimal MedicalPensionMoney { get; set; }
        public string ApproveDate { get; set; }
        public string StartDate { get; set; }
        public string FinishDate { get; set; }
        public string MedicalPensionStatus { get; set; }
        public int? MedicalCostTypesId { get; set; }
        public string? MedicalCostTypesName { get; set; }
    }
}
