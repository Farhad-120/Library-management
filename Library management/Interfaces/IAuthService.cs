using Library_management.DTOs;

public interface IAuthService
{
    Task<string> RegisterAsync(RegisterDto model);
    Task<string> LoginAsync(LoginDto model);
}