using AutoMapper;
using GymMangmentSystem.Entities;
using GymMangmentSystem.ViewModels.Members;
using GymMangmentSystem.ViewModels.Membership;
using System.Net;

namespace GymMangmentSystem.Profiles
{
    public class MappigProfile : Profile
    {
        public MappigProfile()
        {

            MapMember();
            MapMembership();
        }
        private void MapMember()
        {

            // Mapping Rules
            CreateMap<Member, MemberViewModel>()
                .ForMember(
                    D => D.Gender,
                    opt => opt.MapFrom(S => S.Gender.ToString())
                );
            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(D => D.Gender, opt => opt.MapFrom(S => S.Gender.ToString()))
                .ForMember(D => D.Address, opt => opt.MapFrom(S => $"{S.adress.BuildingNumber} | {S.adress.street} - {S.adress.city}"))
                .ForMember(D => D.DateOfBirth, opt => opt.MapFrom(S => S.DateOfBirth.ToString("yyyy-MM-dd")))
                .ForMember(D => D.PlanName, opt => opt.MapFrom(S => S.Plans.Any() ? S.Plans.FirstOrDefault().Plan.Name : null))
                .ForMember(D => D.MembershipStatus, opt => opt.MapFrom(S => S.Plans.OrderByDescending(P => P.EndDate).Select(P => P.Status).FirstOrDefault()))
                .ForMember(D => D.MembershipStartDate, opt => opt.MapFrom(S => S.Plans.OrderByDescending(P => P.EndDate).Select(P => P.StartDate.ToString("yyyy-MM-dd")).FirstOrDefault()))
                .ForMember(D => D.MembershipEndDate, opt => opt.MapFrom(S => S.Plans.OrderByDescending(P => P.EndDate).Select(P => P.EndDate.ToString("yyyy-MM-dd")).FirstOrDefault()));

            CreateMap<Member, UpdateMemberViewModel>()
               .ForMember(D => D.BuildingNumber, opt => opt.MapFrom(S => S.adress.BuildingNumber))
               .ForMember(D => D.City, opt => opt.MapFrom(S => S.adress.city))
               .ForMember(D => D.Street, opt => opt.MapFrom(S => S.adress.street));

            CreateMap<CreateMemberViewModel, Member>()
               .ForMember(D => D.adress, opt => opt.MapFrom(S => new Adress() { BuildingNumber = S.BuildingNumber, city = S.City, }));

            CreateMap<UpdateMemberViewModel, Member>()
              .ForMember(D => D.Name, opt => opt.Ignore())
               .AfterMap((src, dest) =>
               {
                   dest.adress.BuildingNumber = src.BuildingNumber;
                   dest.adress.city = src.City;
                   dest.adress.street = src.Street;
                   dest.UpdateAt = DateTime.Now;
               })
               ;
        }
        private void MapMembership()
        {
            CreateMap<MemberShip, MembershipViewModel>()
                .ForMember(D => D.MemberName,
                    opt => opt.MapFrom(S => S.Member.Name))
                .ForMember(D => D.PlanName,
                    opt => opt.MapFrom(S => S.Plan.Name));

            CreateMap<Member, MemberSelectListViewModel>();

            CreateMap<Plan, PlantSelectListViewModel>();
        }
    }
}