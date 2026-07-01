using AutoMapper;
using GymManagementSystem.Models;
using GymManagementSystem.ViewModels;

namespace GymManagementSystem.Mapping;

public class GymMappingProfile : Profile
{
    public GymMappingProfile()
    {
        CreateMap<Plan, PlanViewModel>().ReverseMap();

        CreateMap<Trainer, TrainerViewModel>();

        CreateMap<TrainerViewModel, Trainer>()
            .ForMember(dest => dest.HireDate, opt => opt.Ignore())
            .ForMember(dest => dest.Sessions, opt => opt.Ignore());

        CreateMap<HealthRecord, HealthRecordViewModel>().ReverseMap();

        CreateMap<Member, MemberViewModel>();

        CreateMap<MemberViewModel, Member>()
            .ForMember(dest => dest.JoinDate, opt => opt.Ignore())
            .ForMember(dest => dest.Memberships, opt => opt.Ignore())
            .ForMember(dest => dest.Bookings, opt => opt.Ignore());

        CreateMap<Session, SessionViewModel>();

        CreateMap<SessionViewModel, Session>()
            .ForMember(dest => dest.Trainer, opt => opt.Ignore())
            .ForMember(dest => dest.Category, opt => opt.Ignore())
            .ForMember(dest => dest.Bookings, opt => opt.Ignore());

        CreateMap<Booking, BookingViewModel>();

        CreateMap<BookingViewModel, Booking>()
            .ForMember(dest => dest.Member, opt => opt.Ignore())
            .ForMember(dest => dest.Session, opt => opt.Ignore());


        CreateMap<Membership, MembershipViewModel>();

        CreateMap<MembershipViewModel, Membership>()
            .ForMember(dest => dest.Member, opt => opt.Ignore())
            .ForMember(dest => dest.Plan, opt => opt.Ignore());
    }
}