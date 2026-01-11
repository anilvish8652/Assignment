namespace Petr.Models
{
    public enum ResponseCode
    {
        Success = 200,
        UserNotFound = 404,
        InValidUser = 400,
        ValidationError = 401,
        ServerError = 500
    }
}
