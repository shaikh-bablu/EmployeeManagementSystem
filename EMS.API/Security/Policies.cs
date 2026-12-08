namespace EMS.API.Security
{
    public static class Policies
    {
        public const string AdminOnly = "AdminOnly";
        public const string HrOrAdmin = "HrOrAdmin";
        public const string AnyAuthenticated = "AnyAuthenticated";
    }
}