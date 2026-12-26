using MaktabTaha.Application.Helpers;
using MaktabTaha.Domain.Entites;
using MediatR;

namespace MaktabTaha.Application.Features.medicalPensionPay.Command.Update
{
    public class UpdateMedicalPensionPayCommand : IRequest<OperationResult<MedicalPensionPay>>
    {
        public int Id { get; set; }
        public int? MedicalPensionId { get; set; } // شماره مستمری
        public string? PayDate { get; set; }
        public string? CaseNumber { get; set; }
        public decimal? MonthlyMoneyAmount { get; set; }
        public int? Year { get; set; }
        public int? Month { get; set; }
        public int? Stage { get; set; }
    }
}
