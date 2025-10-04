using AutoMapper;
using ExaminationSystem.Dtos.CourseDtos;
using ExaminationSystem.Entities;
using ExaminationSystem.ViewModels.Response;

namespace ExaminationSystem.Dtos.StudentDtos
{
    public class StudentProfile : Profile
    {
        public StudentProfile()
        {
            CreateMap<StudentExam, StudentExamResponse>();

            CreateMap<Student, RegistrationResponseViewModel>();

        }
    }
}
