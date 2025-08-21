namespace BiteBell.AuthAPI.DTOs
{
    public class AuthResponse
    {
        public string Token { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
    }
}
