namespace MaktabTaha.Application.DTO_s.medicalPensionPay.Create
{
    public class CreateMedicalPensionPayDTO
    {
        public int MedicalPensionId { get; set; }
        public string PayDate { get; set; }
        public string CaseNumber { get; set; }
        public decimal Money { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public int Stage { get; set; }
    }
}
