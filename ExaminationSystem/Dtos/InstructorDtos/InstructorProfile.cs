using AutoMapper;
using ExaminationSystem.Dtos.CourseDtos;
using ExaminationSystem.Entities;
using ExaminationSystem.ViewModels.Response;
namespace ExaminationSystem.Dtos.InstructorDtos
{
    public class InstructorProfile : Profile
    {
        public InstructorProfile()
        {
            CreateMap<Instructor, RegistrationResponseViewModel>();
        }
    }
}
