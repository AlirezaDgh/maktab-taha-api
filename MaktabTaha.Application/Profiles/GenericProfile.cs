using AutoMapper;
using MaktabTaha.Application.DTO_s.attachment.List;
using MaktabTaha.Application.DTO_s.attachment.Single;
using MaktabTaha.Application.DTO_s.caseDesc.Single;
using MaktabTaha.Application.DTO_s.caseDonorHelps.Create;
using MaktabTaha.Application.DTO_s.caseDonorHelps.List;
using MaktabTaha.Application.DTO_s.caseDonorHelpsOnvani.Create;
using MaktabTaha.Application.DTO_s.caseDonorHelpsOnvani.List;
using MaktabTaha.Application.DTO_s.casePerson.List;
using MaktabTaha.Application.DTO_s.casePerson.Single;
using MaktabTaha.Application.DTO_s.donor.Single;
using MaktabTaha.Application.DTO_s.lifePension.Single;
using MaktabTaha.Application.DTO_s.lifePensionPay.Single;
using MaktabTaha.Application.DTO_s.medicalPension.Single;
using MaktabTaha.Application.DTO_s.medicalPensionPay.Single;
using MaktabTaha.Application.DTO_s.Moshavereh.Single;
using MaktabTaha.Application.DTO_s.Moshavereh.Update;
using MaktabTaha.Application.DTO_s.onvaniPage.SingleForTasvib;
using MaktabTaha.Application.DTO_s.onvaniPage.SingleForUpdate;
using MaktabTaha.Application.DTO_s.person.List;
using MaktabTaha.Application.DTO_s.person.Search;
using MaktabTaha.Application.DTO_s.person.Single;
using MaktabTaha.Application.DTO_s.Requests.List;
using MaktabTaha.Application.DTO_s.Requests.Single;
using MaktabTaha.Application.DTO_s.tahghigh.Single;
using MaktabTaha.Application.DTO_s.tahghigh.Update;
using MaktabTaha.Application.DTO_s.tasvib.Update;
using MaktabTaha.Application.DTO_s.users.list;
using MaktabTaha.Application.DTO_s.users.single;
using MaktabTaha.Application.Features.attachment.Command.Update;
using MaktabTaha.Application.Features.caseDesc.Command.Create;
using MaktabTaha.Application.Features.caseDesc.Command.Update;
using MaktabTaha.Application.Features.caseDonorHelps.Command.Create;
using MaktabTaha.Application.Features.caseDonorHelps.Command.Update;
using MaktabTaha.Application.Features.caseDonorHelpsOnvani.Command.Create;
using MaktabTaha.Application.Features.caseDonorHelpsOnvani.Command.Update;
using MaktabTaha.Application.Features.casePerson.Command.Create;
using MaktabTaha.Application.Features.casePerson.Command.Update;
using MaktabTaha.Application.Features.donor.Command.Create;
using MaktabTaha.Application.Features.donor.Command.Update;
using MaktabTaha.Application.Features.lifePension.Command.Update;
using MaktabTaha.Application.Features.lifePensionPay.Command.Update;
using MaktabTaha.Application.Features.medicalPension.Command.Update;
using MaktabTaha.Application.Features.medicalPensionPay.Command.Update;
using MaktabTaha.Application.Features.medicalTemporary.Command.Pay;
using MaktabTaha.Application.Features.moshavereh.Command.Create;
using MaktabTaha.Application.Features.moshavereh.Command.Update;
using MaktabTaha.Application.Features.onvaniPage.Command.Approve;
using MaktabTaha.Application.Features.onvaniPage.Command.Create;
using MaktabTaha.Application.Features.onvaniPage.Command.ManagerAccept;
using MaktabTaha.Application.Features.onvaniPage.Command.Update;
using MaktabTaha.Application.Features.onvaniPage.Command.UpdateBeforeManagerAccept;
using MaktabTaha.Application.Features.permission.Command.Create;
using MaktabTaha.Application.Features.permission.Command.Delete;
using MaktabTaha.Application.Features.permission.Command.Update;
using MaktabTaha.Application.Features.person.Command.Create;
using MaktabTaha.Application.Features.person.Command.Update;
using MaktabTaha.Application.Features.request.Command.Approve;
using MaktabTaha.Application.Features.request.Command.Create;
using MaktabTaha.Application.Features.request.Command.Update;
using MaktabTaha.Application.Features.role.Command.create;
using MaktabTaha.Application.Features.role.Command.delete;
using MaktabTaha.Application.Features.role.Command.update;
using MaktabTaha.Application.Features.role_permission.Command.Create;
using MaktabTaha.Application.Features.role_permission.Command.Delete;
using MaktabTaha.Application.Features.role_permission.Command.Update;
using MaktabTaha.Application.Features.tahghigh.Command.Create;
using MaktabTaha.Application.Features.tahghigh.Command.Update;
using MaktabTaha.Application.Features.tasvib.Command.Create;
using MaktabTaha.Application.Features.tasvib.Command.Update;
using MaktabTaha.Application.Features.user.Command.Create;
using MaktabTaha.Application.Features.user.Command.delete;
using MaktabTaha.Application.Features.user.Command.update;
using MaktabTaha.Domain.Common;
using MaktabTaha.Domain.Entites;
using MaktabTaha.Domain.Entites.BaseEntities.Enums;

namespace MaktabTaha.Application.Profiles
{
    public class GenericProfile : Profile
    {
        public GenericProfile()
        {
            //USER
            CreateMap<CreateUserCommand, User>();
            CreateMap<UpdateUserCommand, User>()
                .ForMember(dest => dest.UserName, opt => opt.Ignore())
                .ForMember(dest => dest.LastEntry, opt => opt.Ignore())
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore());
            CreateMap<DeleteUserCommand, User>();
            CreateMap<AuthViewModel, User>();

            CreateMap<User, UserListDTO>();
            CreateMap<User, UserSingleDTO>();

            //PERMISSION
            CreateMap<CreatePermissionCommand, Permission>();
            CreateMap<UpdatePermissionCommand, Permission>();
            CreateMap<DeletePermissionCommand, Permission>();

            //ROLE PERMISSION
            CreateMap<CreateRolePermissionCommand, RolePermission>();
            CreateMap<UpdateRolePermissionCommand, RolePermission>();
            CreateMap<DeleteRolePermissionCommand, RolePermission>();

            //Request
            CreateMap<CreateRequestCommand, Request>();
            CreateMap<UpdateRequestCommand, Request>();
            CreateMap<Request, RequestListDTO>()
                .ForMember(
                    dest => dest.RequestTypeTitle,
                    opt => opt.MapFrom(src => src.RequestType != null
                        ? src.RequestType.RequestTypeName
                        : null)
                )
                .ForMember(
                    dest => dest.HouseHeadStatusTitle,
                    opt => opt.MapFrom(src => src.HouseHeadStatus != null
                        ? src.HouseHeadStatus.Name
                        : null)
                )
                .ForMember(
                    dest => dest.RefererName,
                    opt => opt.MapFrom(src => src.Referer != null
                        ? $"{src.Referer.Firstname} {src.Referer.Lastname}"
                        : null)
                )
                .ForMember(
                    dest => dest.NationaltyTitle,
                    opt => opt.MapFrom(src => src.Nationalty != null
                        ? src.Nationalty.NationalityName
                        : null)
                )
                .ForMember(
                    dest => dest.ProvinceTitle,
                    opt => opt.MapFrom(src => src.Province != null
                        ? src.Province.ProvinceName
                        : null)
                )
                .ForMember(
                    dest => dest.CityTitle,
                    opt => opt.MapFrom(src => src.City != null
                        ? src.City.CityName
                        : null)
                )             
                .ForMember(
                    dest => dest.GenderTitle,
                    opt => opt.MapFrom(src => src.Gender != null
                        ? src.Gender.GenderName
                        : null)
                )
                .ForMember(
                    dest => dest.AreaTitle,
                    opt => opt.MapFrom(src => src.Area != null
                        ? src.Area.AreaName
                        : null)
                )
                .ForMember(
                    dest => dest.ReligonTitle,
                    opt => opt.MapFrom(src => src.Religon != null
                        ? src.Religon.ReligonName
                        : null)
                )
                .ForMember(
                    dest => dest.RequestStatusTitle,
                    opt => opt.MapFrom(src => src.RequestStatus != null
                        ? src.RequestStatus.RequestStatusName
                        : null)
                )
                .ForMember(
                    dest => dest.FullName,
                    opt => opt.MapFrom(src =>
                        $"{src.ClientFirstName} {src.ClientLastName}".Trim()
                    )
                ); 
            CreateMap<Request, RequestSingleDTO>()
                    .ForMember(
                    dest => dest.RequestTypeName,
                    opt => opt.MapFrom(src => src.RequestType != null
                        ? src.RequestType.RequestTypeName
                        : null)
                )
                .ForMember(
                    dest => dest.HouseHeadStatusName,
                    opt => opt.MapFrom(src => src.HouseHeadStatus != null
                        ? src.HouseHeadStatus.Name
                        : null)
                )
                .ForMember(
                    dest => dest.RefererName,
                    opt => opt.MapFrom(src => src.Referer != null
                        ? $"{src.Referer.Firstname} {src.Referer.Lastname}"
                        : null)
                )
                .ForMember(
                    dest => dest.NationaltyName,
                    opt => opt.MapFrom(src => src.Nationalty != null
                        ? src.Nationalty.NationalityName
                        : null)
                )
                .ForMember(
                    dest => dest.ProvinceName,
                    opt => opt.MapFrom(src => src.Province != null
                        ? src.Province.ProvinceName
                        : null)
                )
                .ForMember(
                    dest => dest.CityName,
                    opt => opt.MapFrom(src => src.City != null
                        ? src.City.CityName
                        : null)
                )
                .ForMember(
                    dest => dest.GenderName,
                    opt => opt.MapFrom(src => src.Gender != null
                        ? src.Gender.GenderName
                        : null)
                )
                .ForMember(
                    dest => dest.AreaName,
                    opt => opt.MapFrom(src => src.Area != null
                        ? src.Area.AreaName
                        : null)
                )
                .ForMember(
                    dest => dest.ReligonName,
                    opt => opt.MapFrom(src => src.Religon != null
                        ? src.Religon.ReligonName
                        : null)
                )
                .ForMember(
                    dest => dest.RequestStatusName,
                    opt => opt.MapFrom(src => src.RequestStatus != null
                        ? src.RequestStatus.RequestStatusName
                        : null)
                )
                .ForMember(
                    dest => dest.FullName,
                    opt => opt.MapFrom(src =>
                        $"{src.ClientFirstName} {src.ClientLastName}".Trim()
                    )
            );
            CreateMap<ApproveRequestCommand, Request>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Attachment, opt => opt.Ignore());

            //ROLE
            CreateMap<CreateRoleCommand, Role>();
            CreateMap<UpdateRoleCommand, Role>();
            CreateMap<DeleteRoleCommand, Role>();

            // Person
            CreateMap<CreatePersonCommand, Person>();
            CreateMap<UpdatePersonCommand,  Person>();
            CreateMap<Person, PersonListDTO>()
                .ForMember(
                    dest => dest.GenderTitle,
                    opt => opt.MapFrom(src => src.Gender != null
                    ? src.Gender.GenderName
                    : null));
            CreateMap<Person, PersonSingleDTO>();
            CreateMap<Person, SearchCasePersonListDTO>();

            // Attachment
            CreateMap<UpdateAttachmentCommand, Attachments>()
                .ForMember(dest => dest.Attach, opt => opt.Ignore());
            CreateMap<Attachments, AttachmentListDTO>();
            CreateMap<Attachments, AttachmentSingleDTO>();

            // Case
            CreateMap<CreateCaseCommand, Case>();
            CreateMap<UpdateCaseCommand, Case>();
            CreateMap<Case, CaseSingleDTO>();
            

            // CasePerosn
            CreateMap<CreateCasePersonCommand, CasePerson>();
            CreateMap<UpdateCasePersonCommand, CasePerson>();
            CreateMap<CasePerson, CasePersonSingleDTO>();
            CreateMap<CasePerson, CasePersonListDTO>();



            // Moshavereh
            CreateMap<CreateMoshaverehcCommand, Moshavereh>();
            CreateMap<Moshavereh, MoshaverehSingleDTO>()
                .ForMember(dest => dest.MoshaverehDate,
                            opt => opt.MapFrom(src => src.MoshaverehDate))
                .ForMember(dest => dest.Id,
                            opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.MoshaverFirstName,
                            opt => opt.MapFrom(src => src.Moshaver.Firstname))
                .ForMember(dest => dest.MoshaverLastName,
                            opt => opt.MapFrom(src => src.Moshaver.Lastname))
                .ForMember(dest => dest.MoshaverFullName,
                            opt => opt.MapFrom(src => src.Moshaver.Firstname + " " + src.Moshaver.Lastname));
            CreateMap<UpdateMoshaverehCommand, Moshavereh>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.MoshaverehDate, opt => opt.Ignore());
            CreateMap<Moshavereh, UpdateMoshaverehDTO>();


            // Tahgigh
            CreateMap<CreateTahghighCommand, Tahghigh>();
            CreateMap<UpdateTahghighCommand, Tahghigh>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.TahghighDate, opt => opt.Ignore());
            CreateMap<Tahghigh, UpdateTahghighDTO>();
            CreateMap<Tahghigh, TahghighSingleDTO>()
                .ForMember(dest => dest.FirstMohagheghName,
                           opt => opt.MapFrom(src => src.FirstMohaghegh != null
                           ? $"{src.FirstMohaghegh.Firstname} {src.FirstMohaghegh.Lastname}"
                           : null))
                .ForMember(dest => dest.SecondMohagheghName,
                           opt => opt.MapFrom(src => src.SecondMohaghegh != null
                           ? $"{src.SecondMohaghegh.Firstname} {src.SecondMohaghegh.Lastname}"
                           : null)); 


            // Donor
            CreateMap<CreateDonorCommand, Donor>();
            CreateMap<UpdateDonorCommand, Donor>();
            CreateMap<Donor, DonorSingleDTO>()

                .ForMember(dest => dest.BirthProvinceName,
                    opt => opt.MapFrom(src => src.BirthProvince != null
                        ? src.BirthProvince.ProvinceName : null))

                .ForMember(dest => dest.BirthCityName,
                    opt => opt.MapFrom(src => src.BirthCity != null
                        ? src.BirthCity.CityName : null))

                .ForMember(dest => dest.NationalityName,
                    opt => opt.MapFrom(src => src.Nationality != null
                        ? src.Nationality.NationalityName : null))

                .ForMember(dest => dest.GenderName,
                    opt => opt.MapFrom(src => src.Gender != null
                        ? src.Gender.GenderName : null))

                .ForMember(dest => dest.MaritalStatusName,
                    opt => opt.MapFrom(src => src.MaritalStatus != null
                        ? src.MaritalStatus.MaritalStatusName : null))

                .ForMember(dest => dest.ReligonName,
                    opt => opt.MapFrom(src => src.Religon != null
                        ? src.Religon.ReligonName : null))

                .ForMember(dest => dest.DonorTypeName,
                    opt => opt.MapFrom(src => src.DonorType != null
                        ? src.DonorType.DonorTypeName : null))

                .ForMember(dest => dest.JobName,
                    opt => opt.MapFrom(src => src.Job != null
                        ? src.Job.JobName : null))

                .ForMember(dest => dest.EducationLevelName,
                    opt => opt.MapFrom(src => src.EducationLevel != null
                        ? src.EducationLevel.EducationLevelName : null))

                .ForMember(dest => dest.EducationStatusName,
                    opt => opt.MapFrom(src => src.EducationStatus != null
                        ? src.EducationStatus.EducationStatusName : null))

                .ForMember(dest => dest.HouseProvinceName,
                    opt => opt.MapFrom(src => src.HouseProvince != null
                        ? src.HouseProvince.ProvinceName : null))

                .ForMember(dest => dest.HouseCityName,
                    opt => opt.MapFrom(src => src.HouseCity != null
                        ? src.HouseCity.CityName : null))

                .ForMember(dest => dest.CharityMainRoleName,
                    opt => opt.MapFrom(src => src.CharityMainRole != null
                        ? src.CharityMainRole.CharityMainRoleName : null))

                .ForMember(dest => dest.ReferrerFirstName,
                    opt => opt.MapFrom(src => src.Referrer != null
                        ? src.Referrer.Firstname : null))

                .ForMember(dest => dest.ReferrerLastName,
                    opt => opt.MapFrom(src => src.Referrer != null
                        ? src.Referrer.Lastname : null))

                .ForMember(dest => dest.ReferrerFullName,
                    opt => opt.MapFrom(src => src.Referrer != null
                        ? src.Referrer.Firstname + " " + src.Referrer.Lastname : null))

                .ForMember(dest => dest.CharityReferralSourceName,
                    opt => opt.MapFrom(src => src.CharityReferralSource != null
                        ? src.CharityReferralSource.CharityReferralSourceName : null));




            // Tasvib
            CreateMap<CreateTasvibCommand, Tasvib>();
            CreateMap<UpdateTasvibCommand, Tasvib>()
                .ForMember(dest => dest.CaseNumber, opt => opt.Ignore());
            CreateMap<Tasvib, UpdateTasvibDTO>();


            // DonorHelpsTasvibDTO
            CreateMap<CreateCaseDonorHelpsTasvibDTO, CaseDonorHelpsTasvib>();
            CreateMap<CreateCaseDonorHelpsForTasvibCommand, CaseDonorHelpsTasvib>();
            CreateMap<UpdateCaseDonorHelpsCommand, CaseDonorHelpsTasvib>()
                .ForMember(dest => dest.CaseNumber, opt => opt.Ignore());
            CreateMap<CaseDonorHelpsTasvib, CaseDonorHelpsTasvibListDTO>();


            // OnvaniPage
            CreateMap<CreateOnvaniPageCommand, OnvaniPage>();
            CreateMap<ApproveOnvaniPageCommand, OnvaniPage>();
            CreateMap<OnvaniPageManagerAcceptCommand, OnvaniPage>();
            CreateMap<UpdateOnvaniPageCommand, OnvaniPage>();
            CreateMap<UpdateBeforeManagerAcceptCommand, OnvaniPage>();
            CreateMap<OnvaniPage, SingleOnvaniPageForUpdateDTO>();
            CreateMap<OnvaniPage, OnvaniPageSingleForTasvibDTO>();

            // DonorHelpsOnvaniDTO
            CreateMap<CreateCaseDonorHelpsOnvaniDTO, CaseDonorHelpsOnvani>();
            CreateMap<CreateCaseDonorHelpsOnvaniCommand, CaseDonorHelpsOnvani>();
            CreateMap<UpdateCaseDonorHelpsOnvaniCommand, CaseDonorHelpsOnvani>();
            CreateMap<CaseDonorHelpsOnvani, CaseDonorHelpsOnvaniListDTO>();


            // LifePension
            CreateMap<UpdateLifePensionCommand, LifePension>();
            CreateMap<LifePension, SingleLifePensionDTO>()
                .ForMember(
                    dest => dest.LifePensionStatusName,
                    opt => opt.MapFrom(src =>
                        src.LivePensionStatus == LifePensionStatusEnum.Active
                            ? "فعال"
                            : "غیرفعال"
                    )
                );


            // LifePensionPay
            CreateMap<LifePensionPay, LifePensionPaySingleDTO>();
            CreateMap<UpdateLifePensionPayCommand, LifePensionPay>();


            // MedicalPension
            CreateMap<UpdateMedicalPensionCommand, MedicalPension>();
            CreateMap<MedicalPension, SingleMedicalPensionDTO>()
                .ForMember(
                    dest => dest.MedicalPensionStatus,
                    opt => opt.MapFrom(src =>
                        src.MedicalPensionStatus == ActiveStatusEnum.Active
                            ? "فعال"
                            : "غیرفعال"
                    )
                );


            // MedicalPensionPay
            CreateMap<MedicalPensionPay, SingleMedicalPensionPayDTO>();
            CreateMap<UpdateMedicalPensionPayCommand, MedicalPensionPay>();


            // MedicalTemporary
            CreateMap<PayMedicalTemporaryCommand,  MedicalTemporary>();
        }
    }
}
