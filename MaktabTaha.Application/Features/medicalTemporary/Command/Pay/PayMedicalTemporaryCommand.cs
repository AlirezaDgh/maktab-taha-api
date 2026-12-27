using MaktabTaha.Application.Helpers;
using MaktabTaha.Domain.Entites;
using MaktabTaha.Domain.Entites.BaseEntities.Enums;
using MediatR;

namespace MaktabTaha.Application.Features.medicalTemporary.Command.Pay
{
    public class PayMedicalTemporaryCommand : IRequest<OperationResult<MedicalTemporary>>
    {
        public int Id { get; set; }
        public PayStatusEnum MedicalTemporaryPayStatus { get; set; } // وضعیت پرداخت : پرداخت شده یا منتظر پرداخت
        public string BankCheck { get; set; } // شماره چک
        public string PeygiriNumber { get; set; } // شماره پیگیری
        public string PayDate { get; set; } // تاریخ پرداخت
        public string PayDescription { get; set; } // توضیحات برگه عنوانی متناظر یا توضیحات برگه تصویب متناظر 

        public int PayerId { get; set; } // پرداخت کننده
    }
}
