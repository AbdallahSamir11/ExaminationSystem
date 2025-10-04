using AutoMapper;
using Azure;
using ExaminationSystem.Dtos.ExamDtos;
using ExaminationSystem.Dtos.StudentDtos;
using ExaminationSystem.Entities;
using ExaminationSystem.Entities.Enums;
using ExaminationSystem.Repository.Implementations;
using ExaminationSystem.Repository.Interfaces;
using ExaminationSystem.ViewModels.Response;
using Microsoft.AspNetCore.Mvc;

namespace ExaminationSystem.Services
{
    public class StudentService
    {
        private readonly IStudentCourseRequestRepository _requestrepo;
        private readonly IStudentRepository _studentRepo;
        private readonly IGenericRepository<Course> _courserepo;
        private readonly IExamRepository _examRepository;
        private readonly IStudentExamRepository _studentExamRepo;
        private readonly IChoiceRepository _choiceRepository;
        private readonly IExamQuestionRepository _examQuestionRepo;
        private readonly IMapper _mapper;

        public StudentService
            (IStudentCourseRequestRepository requestrepo , 
            IStudentRepository studentRepo , 
            IGenericRepository<Course> courserepo ,
            IExamRepository examRepository,
            IStudentExamRepository studentExamRepo,
            IChoiceRepository choiceRepository,
            IExamQuestionRepository examQuestionRepo,
            IMapper mapper)
        {
            _requestrepo = requestrepo;
            _studentRepo = studentRepo;
            _courserepo = courserepo;
            _examRepository = examRepository;
            _studentExamRepo = studentExamRepo;
            _choiceRepository = choiceRepository;
            _examQuestionRepo = examQuestionRepo;
            _mapper = mapper;
        }

        public async Task<ResponseViewModel<StudentCourseRequestResponse>> RequestToJoinCourse(int studentId, int courseId)
        {
            var student = await _studentRepo.GetById(studentId);

            if (student == null) 
                return new FailureResponseViewModel<StudentCourseRequestResponse>
                 (
                    ErrorCode.StudentNotFound,
                    "Student Not Found."
                 );

            var course = await _courserepo.GetById(courseId);

            if (course == null)
                return new FailureResponseViewModel<StudentCourseRequestResponse>
                 (
                    ErrorCode.CourseNotFound,
                    "Course Not Found."
                 );

            var isAlreadyRequested = await _requestrepo.HasActiveRequest(studentId, courseId);

            if (isAlreadyRequested)
            {
                return new FailureResponseViewModel<StudentCourseRequestResponse>
                 (
                    ErrorCode.AlreadyRequested,
                    "You already have a pending or processed request for this course."
                 );
            }

            var request = new StudentCourseRequest
            {
                StudentId = studentId,
                CourseId = courseId,
                Status = RequestStatus.Pending,
                RequestedAt = DateTime.UtcNow
            };

            await _requestrepo.Add(request);

            var Response = _mapper.Map<StudentCourseRequestResponse>(request);

            return new SuccessResponseViewModel<StudentCourseRequestResponse>
             (
                 Response,
                 "Request submitted successfully. Wait for instructor approval."
            );
        }


        public async Task<ResponseViewModel<TakeQuizDto>> TakeQuiz(int StudentId, int ExamId)
        {
            var student = await _studentRepo.GetById(StudentId);

            if (student == null)
                return new FailureResponseViewModel<TakeQuizDto>
                 (
                    ErrorCode.StudentNotFound,
                    "Student Not Found."
                 );

            var exam = await _examRepository.GetById(ExamId);

            if (exam == null)
                return new FailureResponseViewModel<TakeQuizDto>
                    (
                         ErrorCode.ExamNotFound,
                         "Exam Not Found."
                    );

            var studentExam = await _studentExamRepo.GeStudentExam(StudentId, ExamId);

            if (studentExam == null)
                return new FailureResponseViewModel<TakeQuizDto>(
                    ErrorCode.ExamNotAssigned,
                    "This exam is not assigned to the student."
                );

            if (studentExam.Grade != null)
                return new FailureResponseViewModel<TakeQuizDto>(
                    ErrorCode.ExamAlreadySubmitted,
                    "You have already submitted this exam."
                );

            var Exam = await _examRepository.GetExamWithQuestionsandChoices(ExamId);

            var takeQuizDto = _mapper.Map<TakeQuizDto>(Exam);

            return new SuccessResponseViewModel<TakeQuizDto>(takeQuizDto);

        }


        public async Task<ResponseViewModel<QuizSubmitResponse>> SubmitQuiz(int studentId, int examId, List<StudentAnswerDto> answers)
        {
            var student = await _studentRepo.GetById(studentId);

            if (student == null)
                return new FailureResponseViewModel<QuizSubmitResponse>
                 (
                    ErrorCode.StudentNotFound,
                    "Student Not Found."
                 );

            var exam = await _examRepository.GetExamWithQuestionsandChoices(examId);

            if (exam == null)
                return new FailureResponseViewModel<QuizSubmitResponse>
                    (
                         ErrorCode.ExamNotFound,
                         "Exam Not Found."
                    );

            var studentExam = await _studentExamRepo.GeStudentExam(studentId, examId);

            if (studentExam == null)
                return new FailureResponseViewModel<QuizSubmitResponse>(
                    ErrorCode.ExamNotAssigned,
                    "This exam is not assigned to the student."
                );

            if (studentExam.Grade != null)
                return new FailureResponseViewModel<QuizSubmitResponse>(
                    ErrorCode.ExamAlreadySubmitted,
                    "You have already submitted this exam."
                );

            int score = 0;

            foreach (var ans in answers)
            {
                var examQuestion = exam.ExamQuestions.FirstOrDefault(eq => eq.QuestionId == ans.QuestionId);
                if (examQuestion == null) continue;

                var correctChoice = examQuestion.Question.Choices.FirstOrDefault(c => c.IsCorrect);
                if (correctChoice != null && correctChoice.Id == ans.ChoiceId)
                {
                    score += examQuestion.Grade;
                }
            }


            studentExam.Grade = score;

            await _studentExamRepo.Update(studentExam);

            var Response = new QuizSubmitResponse
            { 
                StudentId = studentId,
                ExamId = examId,    
                Grade = score,
            };


            return new SuccessResponseViewModel<QuizSubmitResponse>(Response);

        }
    }
}
