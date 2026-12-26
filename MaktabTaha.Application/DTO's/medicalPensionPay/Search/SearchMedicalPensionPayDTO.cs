namespace MaktabTaha.Application.DTO_s.medicalPensionPay.Search
{
    public class SearchMedicalPensionPayDTO
    {
        public int? CaseNumberFrom { get; set; }
        public int? CaseNumberTo { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
    }
}
