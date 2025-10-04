namespace ExaminationSystem.Entities.Enums
{
    public enum ErrorCode
    {
        NoError = 0 ,

       
        InstructorNotFound = 101,
        NotTheInstructoroftheCourse=102,
        ThereIsNoPendingRequests = 103,


        CourseNotFound = 201,  
        InvalidCourseData = 203,
        CourseAlreadyDeleted = 204,

        FinalExamExistsForThisCorse = 301,
        ExamNotFound = 302,
        ExamAlreadyDeleted = 303,
        ExceededQuestionLimitInExam = 304,
        ExamAlreadyAssigned=305,
        ExamNotAssigned=306,
        ExamAlreadySubmitted=307,


        QuestionNotFound = 401,
        QuestionIsAlreadyDeleted = 402,

        QuestionAlreadyAssignedToExam = 501,

        ChoiceNotFound = 601,
        CannotDeleteCorrectChoice=602,

        AlreadyRequested=701,

        StudentNotFound = 801,
        StudentNotInCourse=802,

        RequestNotFound = 901,
        InvalidCredentials=902,

    }
}
