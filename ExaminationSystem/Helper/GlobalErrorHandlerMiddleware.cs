
using ExaminationSystem.Entities.Enums;
using ExaminationSystem.ViewModels.Response;

namespace ExaminationSystem.Helper
{
    public class GlobalErrorHandlerMiddleware : IMiddleware
    {

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {

                var response = new ResponseViewModel<bool>()
                {
                    Data = false,
                    Errorcode = ErrorCode.NoError,
                    Message = ex.Message
                };

                await context.Response.WriteAsJsonAsync(response);

            }
        }
    }
}
