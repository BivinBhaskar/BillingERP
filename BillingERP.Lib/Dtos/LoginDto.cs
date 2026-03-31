namespace BillingERP.Lib.Dtos
{
    public class LoginDto
    {
        public string UserName { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
    public class LoginResponseDto
    {
        public string Token { get; set; } = null!;
    }
}