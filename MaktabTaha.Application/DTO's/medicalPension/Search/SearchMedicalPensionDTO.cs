using MaktabTaha.Domain.Entites.BaseEntities.Enums;

namespace MaktabTaha.Application.DTO_s.medicalPension.Search
{
    public class SearchMedicalPensionDTO
    {
        public string? CaseNumber { get; set; }
        public ActiveStatusEnum? MedicalPensionStatusEnum { get; set; }
        public string? StartDate { get; set; }
        public string? FinishDate { get; set; }
    }
}
