namespace BiteBell.UserAPI.DTOs
{
    public class AuthResponse
    {
        public string Token { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }

        public string UserRole { get; set; }
    }
}
