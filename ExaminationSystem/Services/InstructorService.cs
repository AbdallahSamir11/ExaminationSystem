using AutoMapper;
using AutoMapper.QueryableExtensions;
using ExaminationSystem.data;
using ExaminationSystem.Dtos.ChoiceDtos;
using ExaminationSystem.Dtos.CourseDtos;
using ExaminationSystem.Dtos.ExamDtos;
using ExaminationSystem.Dtos.QuestionDtos;
using ExaminationSystem.Dtos.StudentDtos;
using ExaminationSystem.Entities;
using ExaminationSystem.Entities.Enums;
using ExaminationSystem.Filters;
using ExaminationSystem.Repository.Implementations;
using ExaminationSystem.Repository.Interfaces;
using ExaminationSystem.ViewModels.Response;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.Services
{
    public class InstructorService
    {
        private readonly IGenericRepository<Course> _courseRepository;
        private readonly IGenericRepository<Instructor> _instrctorrepo;
        private readonly IGenericRepository<Question> _questionrepo;
        private readonly IExamQuestionRepository _examQuestionRepository;
        private readonly IChoiceRepository _choiceRepository;
        private readonly IStudentCourseRequestRepository _strcourseRequestRepo;
        private readonly IStudentCourseRepository _studentCourseRepo;
        private readonly IStudentRepository _studentRepository;
        private readonly IStudentExamRepository _studentExamRepo;
        private readonly IExamRepository _examrepo;
        private readonly IMapper _mapper;

        public InstructorService(
            IGenericRepository<Course> courseRepository,
            IGenericRepository<Instructor> instrctorrepo,
            IExamRepository examrepo,
            IGenericRepository<Question> questionrepo,
            IExamQuestionRepository examQuestionRepository ,
            IChoiceRepository choiceRepository, 
            IStudentCourseRequestRepository strcourseRequestRepo,
            IStudentCourseRepository studentCourseRepo,
            IStudentRepository studentRepository,
            IStudentExamRepository studentExamRepo,
            IMapper mapper) 
        {
            _courseRepository = courseRepository;
            _instrctorrepo = instrctorrepo;
            _examrepo = examrepo;
            _mapper = mapper;
            _questionrepo = questionrepo;
            _examQuestionRepository = examQuestionRepository;
            _choiceRepository = choiceRepository;
            _strcourseRequestRepo = strcourseRequestRepo;
            _studentCourseRepo = studentCourseRepo;
            _studentRepository = studentRepository;
            _studentExamRepo = studentExamRepo;
        }

        #region Course Management
        public async Task<ResponseViewModel<CourseCreateResponseDto>> AddCourse(CourseCreateDto dto, int InstructorId)
        {
            // Take InstructorId from the Token and remove it from the dto

            var isInstructorExist = await IsInstructorExist(InstructorId);

            if (!isInstructorExist)
                 return new FailureResponseViewModel<CourseCreateResponseDto>
                    (
                        ErrorCode.InstructorNotFound,
                        "Instructor not found" 
                   );

            var course = _mapper.Map<Course>(dto);

            course.InstructorId = InstructorId;

            await _courseRepository.Add(course);

            var courseRespons = _mapper.Map<CourseCreateResponseDto>(course);


            return new SuccessResponseViewModel<CourseCreateResponseDto>
                    (
                         courseRespons,
                         "Course added successfully"
                    );
        }

        public async Task<ResponseViewModel<IEnumerable<GetAllCoursesDto>>> GetAllCourses(int InstructorId)
        {
            var isInstructorExist =  await IsInstructorExist(InstructorId);

            if (!isInstructorExist)
                return new FailureResponseViewModel<IEnumerable<GetAllCoursesDto>>
                   (
                       ErrorCode.InstructorNotFound,
                       "Instructor not found"
                  );

            var Courses = _courseRepository.GetAll().Where(C => C.InstructorId == InstructorId && C.IsDeleted == false);

            if (!Courses.Any())
                return new FailureResponseViewModel<IEnumerable<GetAllCoursesDto>>
                   (
                       ErrorCode.CourseNotFound,
                       "Courses not found"
                  );


            var AllCoursesDto = Courses.ProjectTo<GetAllCoursesDto>(_mapper.ConfigurationProvider).ToList();

            return new SuccessResponseViewModel<IEnumerable<GetAllCoursesDto>>
                    (
                         AllCoursesDto
                    );
        }

        public async Task<ResponseViewModel<CourseResponse?>> GetCourseById(int InstructorId, int CourseId)
        {
            var isInstructorExist = await IsInstructorExist(InstructorId);

            if (!isInstructorExist)
                return new FailureResponseViewModel<CourseResponse?>
                   (
                       ErrorCode.InstructorNotFound,
                       "Instructor not found"
                  );

            var course = await _courseRepository.GetById(CourseId);

            if (course == null)
                return new FailureResponseViewModel<CourseResponse?>
                   (
                       ErrorCode.CourseNotFound,
                       "Course not found"
                  );
            if (course.InstructorId != InstructorId)
                return new FailureResponseViewModel<CourseResponse?>
                   (
                       ErrorCode.NotTheInstructoroftheCourse,
                       "This Instructor is not The Instructor of this Course."
                  );

            var CourseResponse = _mapper.Map<CourseResponse>(course);  

            return new SuccessResponseViewModel<CourseResponse?>
                    (
                         CourseResponse
                    );
        }

        public async Task<ResponseViewModel<CourseResponse?>> UpdateCourse(int InstructorId, CourseUpdateDto course)
        {

            var courseResponse = await GetCourseById(InstructorId, course.Id);

            if (!courseResponse.IsSuccess )
                return courseResponse;

            var ExistingCourseEntity = await _courseRepository.GetById(course.Id);

            if (ExistingCourseEntity == null)
            {
                return new FailureResponseViewModel<CourseResponse?>
                (
                    ErrorCode.CourseNotFound,
                    "Course not found"
                );
            }

            _mapper.Map(course, ExistingCourseEntity);

            ExistingCourseEntity.UpdatedBy = InstructorId;
            ExistingCourseEntity.UpdatedDate = DateTime.Now;

            await _courseRepository.Update(ExistingCourseEntity);

            var courseresponse = _mapper.Map<CourseResponse>(ExistingCourseEntity);

            return new SuccessResponseViewModel<CourseResponse?>
                    (
                         courseresponse,
                         "Course Updated Succfully."
                    );
        }

        public async Task<ResponseViewModel<CourseResponse?>> SoftDeleteCourse(int InstructorId, int CourseId)
        {
            var courseResponse = await GetCourseById(InstructorId, CourseId);

            if (!courseResponse.IsSuccess)
                return courseResponse;

            var isDeleted = await _courseRepository.SoftDelete(InstructorId, CourseId);
            if (!isDeleted)
                return new FailureResponseViewModel<CourseResponse?>
                    (
                         ErrorCode.CourseNotFound,
                         "Course Not Found."
                    );

            return new SuccessResponseViewModel<CourseResponse?>
                    (
                         courseResponse.Data,
                         "Course Deleted Succfully."
                    );

        }

        #endregion

        #region Exam Management
        public async Task<ResponseViewModel<ExamResponse>> AddExam(int InstructorId, ExamCreateDto dto)
        {
            var isInstructorExist = await IsInstructorExist(InstructorId);
            if (!isInstructorExist)
                return new FailureResponseViewModel<ExamResponse>
                   (
                       ErrorCode.InstructorNotFound,
                       "Instructor not found"
                  );

            if (dto.ExamType == ExamType.Final)
            {
                bool IsFinalExists = await _examrepo.ExistsFinalExamForCourse(dto.CourseId);
                if (IsFinalExists)
                {
                    return new FailureResponseViewModel<ExamResponse>
                        (
                            ErrorCode.FinalExamExistsForThisCorse,
                            "Final Exam Exists For This Corse ."
                        );
                }

            }

            var course = await GetCourseById(InstructorId, dto.CourseId);

            if (!course.IsSuccess)
            {
                return new FailureResponseViewModel<ExamResponse>
                        (
                            course.Errorcode,
                            course.Message
                        );
            }

            var exam = _mapper.Map<Exam>(dto);
            exam.CreatedBy = InstructorId;

            await _examrepo.Add(exam);

            var examResponse = _mapper.Map<ExamResponse>(exam);

            return new SuccessResponseViewModel<ExamResponse>
                    (
                         examResponse,
                         "Exam Added Succfully."
                    );
        }

        public async Task<ResponseViewModel<ExamResponse>> GetExamById(int InstructorId, int ExamId)
        {
            var isInstructorExist = await IsInstructorExist(InstructorId);

            if (!isInstructorExist)
                return new FailureResponseViewModel<ExamResponse>
                   (
                       ErrorCode.InstructorNotFound,
                       "Instructor not found"
                  );

            var exam = await _examrepo.GetById(ExamId);

            if (exam == null)
                return new FailureResponseViewModel<ExamResponse>
                   (
                       ErrorCode.ExamNotFound,
                       "Exam not found"
                  );

            var Course = await GetCourseById(InstructorId, exam.CourseId);

            if (!Course.IsSuccess)
                return new FailureResponseViewModel<ExamResponse>
                   (
                       Course.Errorcode,
                       Course.Message
                  );

            var examResponse = _mapper.Map<ExamResponse>(exam);

            return new SuccessResponseViewModel<ExamResponse>
                    (
                         examResponse
                    );
        }

        public async Task<ResponseViewModel<ExamResponse>> EditExam(int InstructorId, ExamUpdateDto dto)
        {
            var examResult = await GetExamById(InstructorId, dto.Id);

            if (!examResult.IsSuccess)
                return examResult;

            var existingExam = await _examrepo.GetById(dto.Id);

            var exam = _mapper.Map(dto, existingExam);

            exam.UpdatedBy = InstructorId;

            await _examrepo.Update(exam);

            var examResponse = _mapper.Map<ExamResponse>(exam);

            return new SuccessResponseViewModel<ExamResponse>
                    (
                         examResponse,
                         "Exam Updated successfully."
                    );

        }

        public async Task<ResponseViewModel<ExamResponse>> SoftDeleteExam(int InstructorId, int ExamId)
        {
            var examResult = await GetExamById(InstructorId, ExamId);

            if (!examResult.IsSuccess)
                return examResult;

            var IsDeleted = await _examrepo.SoftDelete(InstructorId, ExamId);
            if (!IsDeleted)
                return new FailureResponseViewModel<ExamResponse>
                    (
                        ErrorCode.ExamNotFound,
                        "Exam Not Found."
                    );

            return new SuccessResponseViewModel<ExamResponse>
                    (
                         examResult.Data,
                         "Exam Deleted successfully."
                    );
        }
        #endregion

        #region Question Management

        public async Task<ResponseViewModel<QuestionResponse>> AddQuestion( QuestionCreateDto dto , int InstructorId)
        {
            var isInstructorExist = await IsInstructorExist(InstructorId);

            if (!isInstructorExist)
                return new FailureResponseViewModel<QuestionResponse>
                   (
                       ErrorCode.InstructorNotFound,
                       "Instructor not found"
                  );

            var question = _mapper.Map<Question>(dto);

            question.InstructorId = InstructorId;

            await _questionrepo.Add(question);

            var questionResponse = _mapper.Map<QuestionResponse>(question);

            return new SuccessResponseViewModel<QuestionResponse>
                    (
                         questionResponse,
                         "Question Added Succfully."
                    );

        }

        public async Task<ResponseViewModel<QuestionResponse>> GetQuestionById(int InstructorId, int QuestionId)
        {
            var isInstructorExist = await IsInstructorExist(InstructorId);

            if (!isInstructorExist)
                return new FailureResponseViewModel<QuestionResponse>
                   (
                       ErrorCode.InstructorNotFound,
                       "Instructor not found"
                  );

            var question = await _questionrepo.GetById(QuestionId);

            if (question == null)
                return new FailureResponseViewModel<QuestionResponse>
                   (
                       ErrorCode.QuestionNotFound,
                       "Question not found"
                  );
            if (question.InstructorId != InstructorId)
                return new FailureResponseViewModel<QuestionResponse>
                   (
                       ErrorCode.NotTheInstructoroftheCourse,
                       "Instructor not authorized to access this question. "
                  );

            var examResponse  = _mapper.Map<QuestionResponse>(question);

            return new SuccessResponseViewModel<QuestionResponse>
                    (
                         examResponse
                    );
        }

        public async Task<ResponseViewModel<QuestionResponse>> UpdateQuestion(int InstructorId, QuestionUpdateDto dto)
        {

            var questionResponse = await GetQuestionById(InstructorId, dto.Id);

            if (!questionResponse.IsSuccess)
                return questionResponse;

            var existingQuestion = await _questionrepo.GetById(dto.Id);

            _mapper.Map(dto, existingQuestion);

            existingQuestion.UpdatedBy = InstructorId;

            await _questionrepo.Update(existingQuestion);

            var response = _mapper.Map<QuestionResponse>(existingQuestion);

            return new SuccessResponseViewModel<QuestionResponse>(response, "Question updated successfully.");


        }

        public async Task<ResponseViewModel<QuestionResponse>> SoftDeleteQuestion(int InstructorId, int QuestionId)
        {
            var questionResponse = await GetQuestionById(InstructorId, QuestionId);
            
            if (!questionResponse.IsSuccess)    
                return questionResponse;

            var IsDeleted = await _questionrepo.SoftDelete(InstructorId, QuestionId);

            if (!IsDeleted) 
                return new FailureResponseViewModel<QuestionResponse>
                    (
                        ErrorCode.QuestionNotFound,
                        "Question Not Found."
                    );

            return new SuccessResponseViewModel<QuestionResponse>
                    (
                         questionResponse.Data,
                         "Question Deleted successfully."
                    ); ;

        }

        public async Task<ResponseViewModel<ExamQuestionResponse>> AssignQuestionToExam(int InstructorId , int QuestionId , int ExamId,int Grade) 
        {
            var questionResponse =await GetQuestionById(InstructorId , QuestionId);

            if (!questionResponse.IsSuccess)
                return new FailureResponseViewModel<ExamQuestionResponse>
                    (
                        questionResponse.Errorcode,
                        questionResponse.Message
                    );


            var examResponse = await GetExamById(InstructorId , ExamId);

            if (!examResponse.IsSuccess)
                return new FailureResponseViewModel<ExamQuestionResponse>
                    (
                        examResponse.Errorcode,
                        examResponse.Message
                    );

            var hasExceededQuestionLimit = await  _examQuestionRepository.HasExceededQuestionLimit(ExamId);

            if ( hasExceededQuestionLimit )
                return new FailureResponseViewModel<ExamQuestionResponse>
                    (
                        ErrorCode.ExceededQuestionLimitInExam,
                        "The exam already reached the maximum allowed number of questions."
                    );

            var questionAlreadyAssigned = await _examQuestionRepository.IsQuestionAssignedToExam(ExamId, QuestionId);

            if (questionAlreadyAssigned)
                return new FailureResponseViewModel<ExamQuestionResponse>(
                    ErrorCode.QuestionAlreadyAssignedToExam,
                    "This question is already assigned to the exam."
                );

            var examQuestion = new ExamQuestion 
            {
                ExamId = ExamId,
                QuestionId = QuestionId,
                Grade = Grade,
                CreatedBy = InstructorId,
                CreatedDate = DateTime.Now
            };

            await _examQuestionRepository.Add( examQuestion );

            var examQuestionResponse = _mapper.Map<ExamQuestionResponse>(examQuestion);

            return new SuccessResponseViewModel<ExamQuestionResponse>
                   (
                        examQuestionResponse,
                        "Question has been assigned to the exam successfully"
                   ); 
        }


        #endregion

        #region MyRegion

        #endregion


        #region Choice Management

        [ServiceFilter(typeof(TransactionFilter))]
        public async Task<ResponseViewModel<ChoiceResponse>> AddChoice(int InstructorId,ChoiceCreateDto dto)
        {

            var QuestionResponse = await GetQuestionById(InstructorId, dto.QuestionId);

            if (!QuestionResponse.IsSuccess)
                return new FailureResponseViewModel<ChoiceResponse>
                   (
                       QuestionResponse.Errorcode,
                       QuestionResponse.Message
                  );

            var choice = _mapper.Map<Choice>(dto);


            if (choice.IsCorrect)
            {
                var ExistingCorrectChoice = await _choiceRepository.GetCorrectChoice(choice.QuestionId);
                if (ExistingCorrectChoice != null)
                {
                    ExistingCorrectChoice.IsCorrect = false;
                    await _choiceRepository.Update(ExistingCorrectChoice);
                }
            }

            choice.CreatedDate = DateTime.Now;

            await _choiceRepository.Add(choice);

            var choiceResponse = _mapper.Map<ChoiceResponse>(choice);


            return new SuccessResponseViewModel<ChoiceResponse>
                   (
                        choiceResponse,
                        "Choice has been Added to the Question successfully"
                   );

        }

        public async Task<ResponseViewModel<ChoiceResponse>> GetChoiceById (int InstructorId , int ChoiceId)
        {
            var isInstructorExist = await IsInstructorExist(InstructorId);

            if (!isInstructorExist)
                return new FailureResponseViewModel<ChoiceResponse>
                   (
                       ErrorCode.InstructorNotFound,
                       "Instructor not found"
                  );

            var choice = await _choiceRepository.GetWithQuestionById(ChoiceId);

            if (choice == null)
                return new FailureResponseViewModel<ChoiceResponse>
                (
                    ErrorCode.ChoiceNotFound,
                    "Choice not found"
                );

            if (choice.Question == null || choice.Question.InstructorId != InstructorId)
                return new FailureResponseViewModel<ChoiceResponse>
                (
                    ErrorCode.NotTheInstructoroftheCourse,
                    "Instructor not authorized to access this choice."
                );

            var choiceResponse = _mapper.Map<ChoiceResponse>(choice);

            return new SuccessResponseViewModel<ChoiceResponse>
                    (
                         choiceResponse
                    );

        }

        public async Task<ResponseViewModel<ChoiceResponse>> EditChoice(int InstructorId, ChoiceUpdateDto Choicedto)
        {
            var choiceResponse = await GetChoiceById(InstructorId, Choicedto.Id);

            if (!choiceResponse.IsSuccess)
                return choiceResponse;

            var existingChoice = await _choiceRepository.GetById(Choicedto.Id);

            if (existingChoice == null)
            {
                return new FailureResponseViewModel<ChoiceResponse>(
                    ErrorCode.ChoiceNotFound,
                    "Choice not found"
                );
            } 

            existingChoice.Text = Choicedto.Text;

            await _choiceRepository.Update(existingChoice);

            var Response = _mapper.Map<ChoiceResponse>(existingChoice);

            return new SuccessResponseViewModel<ChoiceResponse>
                    (
                         Response,
                         "Choice has been Updated successfully ."
                    );

        }

        public async Task<ResponseViewModel<ChoiceResponse>> DeleteChoice (int InstructorId, int ChoiceId)
        {
            var isInstructorExist = await IsInstructorExist(InstructorId);

            if (!isInstructorExist)
                return new FailureResponseViewModel<ChoiceResponse>
                   (
                       ErrorCode.InstructorNotFound,
                       "Instructor not found"
                  );

            var choice = await _choiceRepository.GetWithQuestionById(ChoiceId);

            if (choice == null)
                return new FailureResponseViewModel<ChoiceResponse>
                (
                    ErrorCode.ChoiceNotFound,
                    "Choice not found"
                );

            if (choice.Question == null || choice.Question.InstructorId != InstructorId)
                return new FailureResponseViewModel<ChoiceResponse>
                (
                    ErrorCode.NotTheInstructoroftheCourse,
                    "Instructor not authorized to access this choice."
                );

            if (choice.IsCorrect)
            {
                return new FailureResponseViewModel<ChoiceResponse>
                (
                   ErrorCode.CannotDeleteCorrectChoice,
                   "You cannot delete the correct choice. Please assign another correct choice first."
                );
            }

                await _choiceRepository.SoftDelete(InstructorId, ChoiceId);

            var choiceResponse = _mapper.Map<ChoiceResponse> (choice);  

            return new SuccessResponseViewModel<ChoiceResponse>
                   (
                        choiceResponse,
                        "Choice has been Deleted successfully"
                   );

        }

        #endregion

        #region MyRegion
        public async Task<bool> IsInstructorExist(int InstructorId)
        {
            var instructor = await _instrctorrepo.GetById(InstructorId);

            if (instructor == null)
                return false;

            return true;
        }

        #endregion

        public async Task<ResponseViewModel<List<CourseRequestsResponse>>> GetRequestsForInstructor(int instructorId)
        {
            var isInstructorExist = await IsInstructorExist(instructorId);

            if (!isInstructorExist)
                return new FailureResponseViewModel<List<CourseRequestsResponse>>
                   (
                       ErrorCode.InstructorNotFound,
                       "Instructor not found"
                  );

            var PendingRequests =await _strcourseRequestRepo.GetPendingRequests(instructorId);

            if (!PendingRequests.Any())
                return new FailureResponseViewModel<List<CourseRequestsResponse>>
                (
                    ErrorCode.ThereIsNoPendingRequests,
                    "No pending requests found for this instructor."
                );

            var courseRequestsResponse = _mapper.Map<List<CourseRequestsResponse>>(PendingRequests);

            return new SuccessResponseViewModel<List<CourseRequestsResponse>>
                   (
                        courseRequestsResponse
                   );
        }
   
        public async Task<ResponseViewModel<CourseRequestsResponse>> RespondToRequest(int instructorId, int requestId, RequestAction action)
        {
            var isInstructorExist = await IsInstructorExist(instructorId);

            if (!isInstructorExist)
                return new FailureResponseViewModel<CourseRequestsResponse>
                   (
                       ErrorCode.InstructorNotFound,
                       "Instructor not found"
                  );

            var courseRequest = await _strcourseRequestRepo.GetPendingRequest(requestId);

            if (courseRequest == null)
                return new FailureResponseViewModel<CourseRequestsResponse>
                   (
                       ErrorCode.RequestNotFound,
                       "Request not found"
                  );

            var course = await _courseRepository.GetById(courseRequest.CourseId);

            if (course == null)
                return new FailureResponseViewModel<CourseRequestsResponse>
                   (
                       ErrorCode.CourseNotFound,
                       "Course not found"
                  );

            if (course.InstructorId!= instructorId)
                return new FailureResponseViewModel<CourseRequestsResponse>
                   (
                       ErrorCode.NotTheInstructoroftheCourse,
                       "This instructor is not the owner of the course."
                  );

            if (action == RequestAction.Approved)
            {
                courseRequest.Status = RequestStatus.Approved;

                var studentCourse = new StudentCourse
                { 
                    StudentId = courseRequest.StudentId,
                    CourseId = courseRequest.CourseId,
                    CreatedBy = instructorId
                };

               await _studentCourseRepo.Add(studentCourse);

            }
            else
                courseRequest.Status = RequestStatus.Rejected;

            await _strcourseRequestRepo.Update(courseRequest);

            var courseRequestsResponse = _mapper.Map<CourseRequestsResponse>(courseRequest);

            return new SuccessResponseViewModel<CourseRequestsResponse>
               (
                    courseRequestsResponse
               );

        }

        public async Task<ResponseViewModel<StudentExamResponse>> AssignExamToStudent(int instructorId, int studentId, int examId)
        {

            var examResponse = await GetExamById(instructorId, examId);

            if (!examResponse.IsSuccess)
                return new FailureResponseViewModel<StudentExamResponse>
                   (
                       examResponse.Errorcode,
                       examResponse.Message
                  );

            var student = await _studentRepository.GetById(studentId);

            if (student == null)    
                return new FailureResponseViewModel<StudentExamResponse>
                   (
                       ErrorCode.StudentNotFound,
                       "Student not found."
                  );

            var isEnrolled = await _studentCourseRepo.IsEnrolledtoCourse(studentId, examResponse.Data.CourseId);
            if (!isEnrolled)
                return new FailureResponseViewModel<StudentExamResponse>
                (
                    ErrorCode.StudentNotInCourse,
                    "Student must be enrolled in the course before assigning exam."
                );

            var studentExam = await _studentExamRepo.GeStudentExam(studentId, examId);
            if (studentExam == null)
                return new FailureResponseViewModel<StudentExamResponse>
                (
                    ErrorCode.ExamAlreadyAssigned,
                    "This student is already assigned to the exam."
                );

            var StudentExam = new StudentExam
            { 
                StudentId = studentId,
                ExamId = examId
            };

            await _studentExamRepo.Add(StudentExam);

            var studentExamResponse = _mapper.Map<StudentExamResponse>(StudentExam);

            return new SuccessResponseViewModel<StudentExamResponse>
               (
                    studentExamResponse,
                    "Student has been assigned to the Exam Successfully ."
               );

        }


        public async Task<ResponseViewModel<List<ExamResultResponse>>> GetExamResults(int instructorId, int examId)
        {

            var exam = await GetExamById(instructorId, examId);

            if (!exam.IsSuccess)
                return new FailureResponseViewModel<List<ExamResultResponse>>
                    (
                         exam.Errorcode,
                         exam.Message
                    );

            var studentExams = await _studentExamRepo.GeExamGrades(examId);

            if ( studentExams == null )
                return new FailureResponseViewModel<List<ExamResultResponse>>
                    (
                         ErrorCode.ExamNotAssigned,
                         "Exam Not Assigned to Any Student."
                    );

            var examResultResponse = studentExams.Select(se => new ExamResultResponse
            {
                StudentId = se.StudentId,
                Grade = se.Grade ?? 0
            }).ToList();

            return new SuccessResponseViewModel<List<ExamResultResponse>>(examResultResponse);

        }

    }
}
