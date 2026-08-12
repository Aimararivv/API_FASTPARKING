using FastParking.DTOs.Auth;

namespace FastParking.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDTO?> Login(LoginDTO dto);
    }
}