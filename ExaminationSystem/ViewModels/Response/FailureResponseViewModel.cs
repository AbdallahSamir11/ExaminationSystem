using ExaminationSystem.Entities.Enums;

namespace ExaminationSystem.ViewModels.Response
{
    public class FailureResponseViewModel<T> : ResponseViewModel<T>
    {
        public FailureResponseViewModel(ErrorCode errorCode,string message)
        {
            IsSuccess = false;
            Errorcode = errorCode;
            Message = message;
        }
    }
}
