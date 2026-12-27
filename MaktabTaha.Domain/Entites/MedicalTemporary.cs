using MaktabTaha.Domain.Common;
using MaktabTaha.Domain.Entites.BaseEntities;
using MaktabTaha.Domain.Entites.BaseEntities.Enums;

namespace MaktabTaha.Domain.Entites
{
    // درمان مقطعی
    public class MedicalTemporary : BaseEntity<int>
    {
        // شماره درمان همان Id در BaseEntity است

        public int? TasvibId { get; set; }
        public Tasvib? Tasvib { get; set; }

        public int? OnvaniPageId { get; set; }
        public OnvaniPage? OnvaniPage { get; set; }

        public string ApproveDate { get; set; } // تاریخ تصویب

        public string CaseNumber { get; set; }
        public Case Case { get; set; }

        public decimal MoneyAmount { get; set; }
        public string PatientNationalCode { get; set; } // کد ملی بیمار

        public int? MedicalCostTypesId { get; set; }
        public MedicalCostTypes? MedicalCostTypes { get; set; } // نوع هزینه

        public ActiveStatusEnum MedicalTemporaryStatus { get; set; } // وضعیت: فعال یا غیر فعال

        public string? NotActiveReason { get; set; }

        public PayStatusEnum MedicalTemporaryPayStatus { get; set; } // وضعیت پرداخت : پرداخت شده یا منتظر پرداخت



        //--------------------------------------------------------------------------------------------------------
        // برای پرداخت:
        public string? BankCheck { get; set; } // شماره چک
        public string? PeygiriNumber { get; set; } // شماره پیگیری
        public string? PayDate { get; set; } // تاریخ پرداخت
        public string? PayDescription { get; set; } // توضیحات برگه عنوانی متناظر یا توضیحات برگه تصویب متناظر 

        public int? PayerId { get; set; } // پرداخت کننده
        public User? Payer { get; set; }


    }
}
