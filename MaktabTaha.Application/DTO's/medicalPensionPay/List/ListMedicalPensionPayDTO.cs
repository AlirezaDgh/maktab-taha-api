namespace MaktabTaha.Application.DTO_s.medicalPensionPay.List
{
    public class ListMedicalPensionPayDTO
    {
        public string CaseNumber { get; set; }
        public string SupervisorFirstName { get; set; }
        public string SupervisorLastName { get; set; }
        public string SupervisorFullName { get; set; }
        public decimal Money { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public int Stage { get; set; }
        public int? MedicalCostTypesId { get; set; }
        public string? MedicalCostTypesName { get; set; }
    }
}
