using ExaminationSystem.Entities.Enums;

namespace ExaminationSystem.ViewModels.Response
{
    public class ResponseViewModel<T>
    {
        public T Data { get; set; }

        public string? Message { get; set; }

        public bool IsSuccess { get; set; }

        public ErrorCode Errorcode { get; set; }
    }
}
