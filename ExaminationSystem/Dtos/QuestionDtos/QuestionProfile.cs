using AutoMapper;
using ExaminationSystem.Dtos.CourseDtos;
using ExaminationSystem.Entities;
using ExaminationSystem.ViewModels.QuestionViewModels;
using ExaminationSystem.ViewModels.Response;

namespace ExaminationSystem.Dtos.QuestionDtos
{
    public class QuestionProfile : Profile
    {
        public QuestionProfile()
        {
            CreateMap<Question, TakeQuestionDto>();

            CreateMap<QuestionCreateDto, Question>()
                .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => DateTime.Now));

            CreateMap<QuestionUpdateDto, Question>()
            .ForMember(dest => dest.UpdatedDate, opt => opt.MapFrom(src => DateTime.Now))
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore());

            CreateMap<Question, QuestionResponse>().ReverseMap();


            CreateMap<QuestionCreateViewModel, QuestionCreateDto>();
            CreateMap<QuestionUpdateViewModel, QuestionUpdateDto>();


        }

    }
}
