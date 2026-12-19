using JwtLearning.Api.DTOs;

namespace JwtLearning.Api.Services;

public interface IJwtTokenService
{
    LoginResponse CreateToken(AuthResponse user);
}
