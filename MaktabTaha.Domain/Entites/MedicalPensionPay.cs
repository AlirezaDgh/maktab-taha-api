using MaktabTaha.Domain.Common;

namespace MaktabTaha.Domain.Entites
{
    // پرداخت مستمری درمان
    public class MedicalPensionPay : BaseEntity<int>
    {
        // Id این جدول شماره مستمری پرداخت درمان است
        public int MedicalPensionId { get; set; } // شماره مستمری درمان
        public MedicalPension MedicalPension { get; set; }
        public string PayDate { get; set; }
        public string CaseNumber { get; set; }
        public Case Case { get; set; }
        public decimal MonthlyMoneyAmount { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public int Stage { get; set; }
    }
}
