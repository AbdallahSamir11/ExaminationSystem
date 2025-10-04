using AutoMapper;
using ExaminationSystem.Entities;
using ExaminationSystem.ViewModels.ChoiceViewModels;
using ExaminationSystem.ViewModels.Response;

namespace ExaminationSystem.Dtos.ChoiceDtos
{
    public class ChoiceProfile : Profile
    {
        public ChoiceProfile()
        {
            CreateMap<Choice, TakeChoiceDto>();

            CreateMap<ChoiceCreateDto, Choice>() ;

            CreateMap<Choice, ChoiceResponse >();

            CreateMap<ChoiceCreateDto, ChoiceResponse>();

            CreateMap<ChoiceCreateViewModel, ChoiceCreateDto>();

            CreateMap<ChoiceUpdateViewModel, ChoiceUpdateDto>();






        }
    }
}
