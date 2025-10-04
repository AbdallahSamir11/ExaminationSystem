using AutoMapper;
using ExaminationSystem.Entities;
using ExaminationSystem.ViewModels.CourseViewModels;
using ExaminationSystem.ViewModels.Response;

namespace ExaminationSystem.Dtos.CourseDtos
{
    public class CourseProfile : Profile
    {
        public CourseProfile()
        {
            CreateMap<CourseCreateDto, Course>()
                .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => DateTime.Now));

            CreateMap<CourseUpdateDto, Course>()
                .ForMember(dest => dest.Id, opt => opt.Ignore()) 
                .ForMember(dest => dest.CreatedBy, opt => opt.Ignore()) 
                .ForMember(dest => dest.CreatedDate, opt => opt.Ignore()) 
                .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore()) 
                .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore()); 

            CreateMap<CourseCreateViewModel, CourseCreateDto>();

            CreateMap<CourseUpdateViewModel , CourseUpdateDto >();

            CreateMap<Course, CourseCreateResponseDto>();

            CreateMap<Course, GetAllCoursesDto>();

            CreateMap<Course, CourseResponse>();

            CreateMap<CourseCreateResponseDto, CourseCreateResponseViewModel>();

            CreateMap<ResponseViewModel<CourseCreateResponseDto>, ResponseViewModel<CourseCreateResponseViewModel>>();
        }
    }
}
