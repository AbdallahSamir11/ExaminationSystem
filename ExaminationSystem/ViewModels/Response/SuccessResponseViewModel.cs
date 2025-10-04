using ExaminationSystem.Entities.Enums;

namespace ExaminationSystem.ViewModels.Response
{
    public class SuccessResponseViewModel<T> : ResponseViewModel<T>
    {
        public SuccessResponseViewModel(T data ,string? message = null) 
        {
            Data = data;
            IsSuccess = true;
            Errorcode = ErrorCode.NoError;
            Message = message;
        }

    }
}
