using SEIE.API.DTOs.Auth;

namespace SEIE.API.Services;

public interface IAuthService
{
    Task<LoginResponseDto> LoginAsync(LoginRequestDto dto);
}
