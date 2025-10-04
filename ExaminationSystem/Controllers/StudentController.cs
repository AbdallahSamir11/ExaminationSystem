using ExaminationSystem.Dtos.ChoiceDtos;
using ExaminationSystem.Dtos.QuestionDtos;
using ExaminationSystem.Dtos.ExamDtos;
using ExaminationSystem.Entities;
using ExaminationSystem.Repository.Implementations;
using ExaminationSystem.Repository.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ExaminationSystem.ViewModels.Response;
using ExaminationSystem.Services;
using AutoMapper;
using ExaminationSystem.Dtos.StudentDtos;
using Microsoft.AspNetCore.Authorization;

namespace ExaminationSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Student")]
    public class StudentController : BaseController
    {
        private readonly StudentService _studentService;
        private readonly IMapper _mapper;
        private readonly IGenericRepository<Student> _Studentrepository;
        private readonly IGenericRepository<Course> _Courserepository;
        private readonly IExamRepository _examrepository;
        private readonly IStudentCourseRepository _studentCourseRepository;

        public StudentController(StudentService studentService,IMapper mapper,IGenericRepository<Student> repository, IGenericRepository<Course> Courserepository, IExamRepository examrepository, IStudentCourseRepository studentCourseRepository)
        {
            _studentService = studentService;
            _mapper = mapper;
            _Studentrepository = repository;
            _studentCourseRepository = studentCourseRepository;
            _Courserepository = Courserepository;
            _examrepository = examrepository;
        }


        [HttpPost("RequestToJoinCourse")]
        public async Task<ResponseViewModel<StudentCourseRequestResponse>> RequestToJoinCourse(int courseId)
        {
            var Response =await _studentService.RequestToJoinCourse(GetCurrentUserId(), courseId);

            return Response;    
        }


        [HttpGet("TakeQuiz")]
        public async Task<ResponseViewModel<TakeQuizDto>> TakeQuiz(int examId)
        {
           return await _studentService.TakeQuiz(GetCurrentUserId(), examId);

        }

        [HttpPost("SubmitQuiz")]
        public async Task<ResponseViewModel<QuizSubmitResponse>> SubmitQuiz(int examId, List<StudentAnswerDto> answers)
        {
            return await _studentService.SubmitQuiz(GetCurrentUserId(), examId, answers);
        }


    }
}
