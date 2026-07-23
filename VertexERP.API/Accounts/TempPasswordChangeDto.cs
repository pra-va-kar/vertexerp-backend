namespace VertexERP.API.Accounts
{
    public class TempPasswordChangeDto
    {
        public string UserId { get; set; }
        public string Token { get; set; }
        public string NewPassword { get; set; }
    }

}
