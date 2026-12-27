using MaktabTaha.Application.Helpers;
using MaktabTaha.Domain.Entites;
using MaktabTaha.Domain.Entites.BaseEntities.Enums;
using MediatR;

namespace MaktabTaha.Application.Features.medicalPension.Command.Update
{
    public class UpdateMedicalPensionCommand : IRequest<OperationResult<MedicalPension>>
    {
        public int Id { get; set; }
        public string? FinishDate { get; set; }
        public ActiveStatusEnum? MedicalPensionStatus { get; set; }
        public string? NotActiveReason { get; set; }

    }
}
