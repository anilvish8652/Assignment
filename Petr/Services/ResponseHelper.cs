using Petr.Interface;
using Petr.Models;

namespace Petr.Services
{
    public class ResponseHelper: IResponseHelper
    {
        public async Task<dynamic> AppResponse(dynamic result, string message, bool WithPaination, bool success = true)

        {

            try
            {
                if (WithPaination)
                {
                    var Result = new AppResponseDataWithPaginaion<dynamic> { message = "", requestid = "", success = success };
                    Result.currentpage = result.CurrentPage;
                    Result.pagesize = result.PageSize;
                    Result.totalpages = result.TotalPages;
                    Result.totalitems = result.TotalItems;
                    Result.orderby = result.OrderBy;
                    Result.orderbydesc = result.OrderByDesc;
                   
                    Result.data = result.Result;
                    Result.message = message;
                    return Result;
                }
                else
                {
                    var Result = new AppResponseData<dynamic> { message = "", requestid = "", success = success };
                    Result.data = result;
                    Result.message = message;
                    return Result;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<dynamic> AppResponse_Petr(dynamic result, string message, bool withPagination,
            bool success = true, ResponseCode responseCode = ResponseCode.Success,
      List<AppErrorResponse>? errors = null)
        {
            try
            {
                if (withPagination)
                {
                    var response = new AppResponseDataWithPaginaion<dynamic>
                    {
                        requestid = "", // _userSession.GetFromSession()?.RequestId,
                        success = success,
                        message = message,
                        statuscode = ((int)responseCode).ToString(),
                        errors = errors,
                        currentpage = result?.CurrentPage ?? 0,
                        pagesize = result?.PageSize ?? 0,
                        totalpages = result?.TotalPages ?? 0,
                        totalitems = result?.TotalItems ?? 0,
                        orderby = result?.OrderBy,
                        orderbydesc = result?.OrderByDesc ?? false,
                        data = result?.Result
                    };

                    return response;
                }
                else
                {
                    var response = new AppResponseData<dynamic>
                    {
                        requestid = "", 
                        success = success,
                        message = message,
                        statuscode = ((int)responseCode).ToString(),
                        errors = errors,
                        data = result
                    };

                    return response;
                }
            }
            catch (Exception ex)
            {
                return new AppResponseData<dynamic>
                {
                    requestid = "",
                    success = false,
                    message = "An unexpected error occurred.",
                    statuscode = ((int)ResponseCode.ServerError).ToString(),
                    errors = new List<AppErrorResponse>
            {
                new AppErrorResponse { message = ex.Message }
            },
                    data = null
                };
            }
        }
    }
}
