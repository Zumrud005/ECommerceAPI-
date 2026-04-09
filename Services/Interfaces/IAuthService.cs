using ECommerceAPI.DTOs;

namespace ECommerceAPI.Services.Interfaces
{
    public interface IAuthService
    {
        Task<string> RegisterAsync(RegisterDto dto);
        Task<LoginResponseDTO> LoginAsync(LoginDto dto);
        Task<string> ForgotPasswordAsync(ForgotPasswordDTO dto);
        Task<string> ResetPasswordAsync(ResetPasswordDTO dto);
    }
}
