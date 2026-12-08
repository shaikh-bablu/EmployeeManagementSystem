namespace EMS.API.Security
{
    public static class Roles
    {
        public const string Admin = "Admin";
        public const string HR = "HR";
        public const string Employee = "Employee";

        public static readonly string[] All = { Admin, HR, Employee };
    }
}