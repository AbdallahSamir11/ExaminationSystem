using AutoMapper;
using ExaminationSystem.Entities;
using ExaminationSystem.ViewModels.Response;
using ExaminationSystem.ViewModels.UserViewModels;

namespace ExaminationSystem.Dtos.UserDtos
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<RegistrationViewModel, RegistrationDto>().ReverseMap();
            CreateMap<RegistrationDto, Instructor>().ReverseMap();
            CreateMap<RegistrationDto, Student>().ReverseMap();

            CreateMap<Instructor, RegistrationResponseDto>().ReverseMap();
            CreateMap<Student, RegistrationResponseDto>().ReverseMap();

            CreateMap<RegistrationResponseDto, RegistrationResponseViewModel>().ReverseMap();


            CreateMap<LoginViewModel, LoginDto>().ReverseMap();
            CreateMap<LoginResponseDto, LoginResponseViewModel>().ReverseMap();

        }
    }
}
