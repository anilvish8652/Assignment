using Petr.Models;

namespace Petr.Interface
{
    public interface IResponseHelper
    {
        Task<dynamic> AppResponse(dynamic result, string Message, bool WithPagination, bool success = true);
        Task<dynamic> AppResponse_Petr(dynamic result, string message, bool withPagination, bool success = true,
             ResponseCode responseCode = ResponseCode.Success, List<AppErrorResponse>? errors = null);

    }
}
