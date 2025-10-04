using AutoMapper;
using ExaminationSystem.Dtos.ChoiceDtos;
using ExaminationSystem.Dtos.CourseDtos;
using ExaminationSystem.Dtos.ExamDtos;
using ExaminationSystem.Dtos.InstructorDtos;
using ExaminationSystem.Dtos.QuestionDtos;
using ExaminationSystem.Entities;
using ExaminationSystem.Entities.Enums;
using ExaminationSystem.Repository.Interfaces;
using ExaminationSystem.Services;
using ExaminationSystem.ViewModels.ChoiceViewModels;
using ExaminationSystem.ViewModels.CourseViewModels;
using ExaminationSystem.ViewModels.ExamViewModels;
using ExaminationSystem.ViewModels.QuestionViewModels;
using ExaminationSystem.ViewModels.Response;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Validations;
using System.Data;

namespace ExaminationSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Instructor")]
    public class InstructorController : BaseController
    {
        private readonly InstructorService _instructorService;
        private readonly IMapper _mapper;

        public InstructorController(InstructorService instructorService, IMapper mapper)
        {
            _instructorService = instructorService;
            _mapper = mapper;
        }

        #region Course Management

        [HttpPost("AddNewCourse")]
        public async Task<ResponseViewModel<CourseCreateResponseViewModel>> AddNewCourse(CourseCreateViewModel course)
        {

            // Take InstructorId from the Token and remove it from the ViewModel
            var coursedto = _mapper.Map<CourseCreateDto>(course);

            var CourseCreateResponseDto = await _instructorService.AddCourse(coursedto,GetCurrentUserId());

            var coursedVm = _mapper.Map<ResponseViewModel<CourseCreateResponseViewModel>>(CourseCreateResponseDto);


            return coursedVm;


        }

        [HttpGet("GetAllCourses")]
        public async Task<ResponseViewModel<IEnumerable<GetAllCoursesDto>>> GetAllCourses()
        {
            // Get the instructorid from the token

            var response = await _instructorService.GetAllCourses(GetCurrentUserId());


            return response;
        }

        [HttpGet("GetCourseById")]
        public async Task<ResponseViewModel<CourseResponse?>> GetCourseById(int courseId)
        {
            // Get the instructorid from the token
            var Response = await _instructorService.GetCourseById(GetCurrentUserId(), courseId);

            return Response;
        }

        [HttpPut("UpdateCourse")]
        public async Task<ResponseViewModel<CourseResponse?>> UpdateCourse(CourseUpdateViewModel course)
        {
            // Get the InstructorId from the Token 

            var courseUpdateDto = _mapper.Map<CourseUpdateDto>(course);

            var CourseUpdatResponse = await _instructorService.UpdateCourse(GetCurrentUserId(), courseUpdateDto);

            return CourseUpdatResponse;
        }

        [HttpDelete("DeleteCourse")]
        public async Task<ResponseViewModel<CourseResponse?>> DeleteCourse(int CourseId)
        {

            var response = await _instructorService.SoftDeleteCourse(GetCurrentUserId(), CourseId);

            return response;
        }

        #endregion

        #region Exam Managment

        [HttpPost("AddExam")]
        public async Task<ResponseViewModel<ExamResponse>> AddExam(ExamCreateViewModel examViewModel)
        {

            var exam = _mapper.Map<ExamCreateDto>(examViewModel);

            var result = await _instructorService.AddExam(GetCurrentUserId(), exam);

            return result;

        }

        [HttpGet("GetExamById")]
        public async Task<ResponseViewModel<ExamResponse>> GetExamById(int ExamId)
        {
            var Response = await _instructorService.GetExamById(GetCurrentUserId(), ExamId);

            return Response;
        }

        [HttpPut("UpdateExam")]
        public async Task<ResponseViewModel<ExamResponse>> UpdateExam(ExamUpdateViewModel ExamUpdatevm)
        {
            var examdto = _mapper.Map<ExamUpdateDto>(ExamUpdatevm);

            var ExamResponse = await _instructorService.EditExam(GetCurrentUserId(), examdto);

            return ExamResponse;
        }

        [HttpDelete("DeleteExam")]
        public async Task<ResponseViewModel<ExamResponse>> DeleteExam(int ExamId)
        {
            var response = await _instructorService.SoftDeleteExam(GetCurrentUserId(), ExamId);
            return response;
        }

        #endregion

        #region Question Manangement

        [HttpPost("AddQuestion")]
        public async Task<ResponseViewModel<QuestionResponse>> AddQuestion(QuestionCreateViewModel questionViewModel)
        {
            var questionDto = _mapper.Map<QuestionCreateDto>(questionViewModel);

            var Response = await _instructorService.AddQuestion(questionDto , GetCurrentUserId());

            return Response;
        }

        [HttpGet("GetQuestionById")]
        public async Task<ResponseViewModel<QuestionResponse>> GetQuestionById(int QuestionId)
        {

            var Response = await _instructorService.GetQuestionById(GetCurrentUserId(), QuestionId);

            return Response;
        }

        [HttpPut("UpdateQuestion")]
        public async Task<ResponseViewModel<QuestionResponse>> UpdateQuestion(QuestionUpdateViewModel QuestionViewModel)
        {
            var questionDto = _mapper.Map<QuestionUpdateDto>(QuestionViewModel);

            var Response = await _instructorService.UpdateQuestion(GetCurrentUserId(), questionDto);

            return Response;
        }

        [HttpDelete("DeleteQuestion")]
        public async Task<ResponseViewModel<QuestionResponse>> DeleteQuestion(int QuestionId)
        {
            var Response = await _instructorService.SoftDeleteQuestion(GetCurrentUserId(), QuestionId);

            return Response;

        }

        [HttpPost("AssignQuestionToExam")]
        public async Task<ResponseViewModel<ExamQuestionResponse>> AssignQuestionToExam(int QuestionId, int ExamId , int Grade)
        {
            var examQuestionResponse = await _instructorService.AssignQuestionToExam(GetCurrentUserId(), QuestionId, ExamId , Grade);

            return examQuestionResponse;
        }
        #endregion

        #region Choice Management

        [HttpPost("AddChoice")]
        public async Task<ResponseViewModel<ChoiceResponse>> AddChoice(int InstructorId, ChoiceCreateViewModel choiceCreateView)
        {
            var choiceCreateDto = _mapper.Map<ChoiceCreateDto>(choiceCreateView);

            var Response = await _instructorService.AddChoice(InstructorId, choiceCreateDto);
            
            return Response;
        }

        [HttpGet("GetChoiceById")]
        public async Task<ResponseViewModel<ChoiceResponse>> GetChoiceById(int InstructorId, int ChoiceId)
        {
            var choiceResponse = await _instructorService.GetChoiceById(InstructorId, ChoiceId);

            return choiceResponse ;  
        }

        [HttpPut("EditChoice")]
        public async Task<ResponseViewModel<ChoiceResponse>> EditChoice (int InstructorId , ChoiceUpdateViewModel choiceUpdateView)
        {
            var choicedto = _mapper.Map<ChoiceUpdateDto>(choiceUpdateView);

            var Response = await _instructorService.EditChoice(InstructorId, choicedto);

            return Response;
        }

        [HttpDelete("DeleteChoice")]
        public async Task<ResponseViewModel<ChoiceResponse>> DeleteChoice (int InstructorId, int ChoiceId)
        {
            var Response = await _instructorService.DeleteChoice(InstructorId, ChoiceId);

            return Response;
        }


        #endregion

        [HttpGet("GetRequestsForInstructor")]
        public async Task<ResponseViewModel<List<CourseRequestsResponse>>> GetRequestsForInstructor()
        {
           return await _instructorService.GetRequestsForInstructor(GetCurrentUserId());
        }

        [HttpPost("RespondToCourseEnrollmentRequest")]
        public async Task<ResponseViewModel<CourseRequestsResponse>> RespondToCourseEnrollmentRequest(int requestId, RequestAction action)
        {
            return await _instructorService.RespondToRequest(GetCurrentUserId(), requestId, action);
        }

        [HttpPost("AssignExamToStudent")]
        public async Task<ResponseViewModel<StudentExamResponse>> AssignExamToStudent(int studentId, int examId)
        {
            return await _instructorService.AssignExamToStudent(GetCurrentUserId(), studentId, examId);    
        }

        [HttpGet("GetExamResults")]
        public async Task<ResponseViewModel<List<ExamResultResponse>>> GetExamResults(int examId)
        {
            return await _instructorService.GetExamResults(GetCurrentUserId(), examId);
        }

        
    }
}
