using VideoGameCharacterApi.Dtos;
using VideoGameCharacterApi.Models;

namespace VideoGameCharacterApi.Services.Interfaces
{
    public interface IAuthService
    {
        Task<bool> Register(CreateRegisterRequest request);
        Task<AuthResponse> Login(CreateLoginRequest request);
        Task Logout(string refreshToken);
        Task<UserProfileResponse?> GetUserProfile(Guid userId);
        Task<AuthResponse> RefreshToken(string token);
        string CreateAccessToken(User user);
    }
}
