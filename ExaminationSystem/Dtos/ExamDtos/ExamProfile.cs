using AutoMapper;
using ExaminationSystem.Dtos.CourseDtos;
using ExaminationSystem.Dtos.QuestionDtos;
using ExaminationSystem.Entities;
using ExaminationSystem.ViewModels.CourseViewModels;
using ExaminationSystem.ViewModels.ExamViewModels;
using ExaminationSystem.ViewModels.Response;

namespace ExaminationSystem.Dtos.ExamDtos
{
    public class ExamProfile : Profile
    {
        public ExamProfile()
        {
            CreateMap<Exam, TakeQuizDto>()
            .ForMember(dest => dest.Questions, opt => opt.MapFrom(src => src.ExamQuestions.Select(eq => eq.Question)));

            CreateMap<Exam, ExamResponse>().ReverseMap();

            CreateMap<ExamCreateViewModel, ExamCreateDto>();

            CreateMap<ExamUpdateViewModel, ExamUpdateDto>();

            CreateMap<ExamUpdateViewModel, ExamUpdateDto>();





            CreateMap<ExamUpdateDto, Exam>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedDate, opt => opt.MapFrom(src => DateTime.Now));

            CreateMap<ExamCreateDto, Exam>()
                .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => DateTime.Now));

            CreateMap<ExamQuestion, ExamQuestionResponse>();

        }
    }
}
