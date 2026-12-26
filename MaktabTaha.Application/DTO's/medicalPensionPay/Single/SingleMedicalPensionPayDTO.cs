namespace MaktabTaha.Application.DTO_s.medicalPensionPay.Single
{
    public class SingleMedicalPensionPayDTO
    {
        public int Id { get; set; }
        public int MedicalPensionId { get; set; } // شماره مستمری
        public string PayDate { get; set; }
        public string CaseNumber { get; set; }
        public decimal MonthlyMoneyAmount { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public int Stage { get; set; }
    }
}
