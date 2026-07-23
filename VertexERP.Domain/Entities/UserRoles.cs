using System.Reflection;

namespace VertexERP.Domain.Entities
{
    public static class UserRoles
    {
        public const string SuperAdmin = "SuperAdmin";
        public const string Admin = "Admin";
        public const string Manager = "Manager";
        public const string User = "User";
        public const string InventoryManager = "InventoryManager";

        public static string[] GetAllRoles()
        {
            FieldInfo[] fields = typeof(UserRoles).GetFields(BindingFlags.Public | BindingFlags.Static);
            string[] roles = new string[fields.Length];
            for (int i = 0; i < fields.Length; i++)
            {
                roles[i] = (string)fields[i].GetValue(null);
            }
            return roles;
        }
    }
}
