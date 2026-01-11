namespace Petr.Models
{
    public class Petr_Consent
    {
        public static string GetUser = "USP_GET_USER_DETAILS";
        public static string UPDATEUSER = "USP_UPDATE_USER_STATUS";
        public static string INSERTRECORDS = "USP_SAVE_USER_RECORDS";
        public static string FETCHUSER = "USP_FETCH_USER";
        public static string USP_GET_USER_ID_USER = "USP_GET_USER_BY_ID_OR_USERNAME";
        public static string UPDATE_RECORDS = "USP_UPDATE_USER_RECORDS";
        public static string  INSERTROD="USP_ASSIGN_ROLE_TO_USER";

        /////role

        public static string CREATEROLE = "USP_CREATE_ROLE";
        public static string UPDATEROLDER= "USP_UPDATE_ROLE";
        public static string GETDETAILS = "USP_GET_ALL_ROLES";
        public static string  GETROLE="USP_GET_ROLE_BY_ID_OR_NAME";
        public static string UPDATEROLE = "USP_UPDATE_ROLE";
        public static string UPDATSTATUSEROLE = "USP_UPDATE_STATUS_ROLE";

        /////
        ///
        public static string SAVETOKEN="USP_SAVE_REFRESH_TOKEN";
        public static string GET_TOKEN="USP_GET_REFRESH_TOKEN";
        public static string REVOKETOKE="USP_REVOKE_REFRESH_TOKEN";


    }
}
