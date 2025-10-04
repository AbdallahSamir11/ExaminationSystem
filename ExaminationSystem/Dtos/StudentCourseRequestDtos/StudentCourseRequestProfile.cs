using AutoMapper;
using ExaminationSystem.Dtos.CourseDtos;
using ExaminationSystem.Entities;
using ExaminationSystem.ViewModels.Response;

namespace ExaminationSystem.Dtos.StudentCourseRequestDtos
{
    public class StudentCourseRequestProfile :Profile
    {
        public StudentCourseRequestProfile()
        {
            CreateMap<StudentCourseRequest, StudentCourseRequestResponse>();

            CreateMap<StudentCourseRequest, CourseRequestsResponse>();


        }
    }
}
