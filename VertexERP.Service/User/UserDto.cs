namespace VertexERP.Service.User
{
    public class UserDto
    {
        public string Id { get; set; }
        public string Email { get; set; }
        public string? UserName { get; set; }
        public string? FullName { get; set; }
        public string? Role { get; set; }
        public string? Designation { get; set; }
        public string? ManagerName { get; set; }
        public string? ManagerId { get; set; }
    }
}
