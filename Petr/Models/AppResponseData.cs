namespace Petr.Models
{
    public class AppResponseData<T>

    {
        public string? requestid { get; set; }
        public bool success { get; set; }
        public string? message { get; set; }
        public string? statuscode { get; set; }
        public List<AppErrorResponse>? errors { get; set; }
        public dynamic? data { get; set; }
    }

    public class AppErrorResponse
    {
        public string? message { get; set; }
        public string? field { get; set; }
    }

    public class AppResponseDataWithPaginaion<T>
    {
        public string? requestid { get; set; }
        public bool success { get; set; }
        public string? message { get; set; }
        public string? statuscode { get; set; }
        public List<AppErrorResponse>? errors { get; set; }
        public int currentpage { get; set; }
        public int pagesize { get; set; }
        public int totalpages { get; set; }
        public int totalitems { get; set; }
        public string? orderby { get; set; }
        public bool orderbydesc { get; set; }
        public dynamic? data { get; set; }
    }
}
