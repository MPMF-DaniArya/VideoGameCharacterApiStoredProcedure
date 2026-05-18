using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VideoGameCharacterApi.Dtos;
using VideoGameCharacterApi.Services.Interfaces;

namespace VideoGameCharacterApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class UserAuthController(IAuthService service) : BaseApiController
    {
        [HttpPost("register")]
        public async Task<IActionResult> Register(CreateRegisterRequest request)
        {
            var isCreatedNewUser = await service.Register(request);

            if (isCreatedNewUser)
            {
                return Created();
            }
            else
            {
                return BadRequest(new
                {
                    Message = "Email sudah terdaftar pada sistem"
                });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(CreateLoginRequest request)
        {
            var response = await service.Login(request);

            if (!response.Success)
            {
                return Unauthorized(new { Message = response.Message });
            }

            // ambil token dari message (sementara) untuk ditaruh di cookie
            SetRefreshTokenCookie(response.Message);
            response.Message = "Login Berhasil!";

            return Ok(response);
        }

        [HttpPost("logout")]
        [Authorize] // pastikan user sudah login sebelum logout
        public async Task<IActionResult> Logout()
        {
            var refreshToken = Request.Cookies["refreshToken"];

            if (!string.IsNullOrEmpty(refreshToken))
            {
                await service.Logout(refreshToken);
            }

            Response.Cookies.Delete("refreshToken");

            return Ok(new { Message = "Logout berhasil dan token telah dicabut" });
        }

        [HttpPost("refresh-token")]
        public async Task<ActionResult<AuthResponse>> RefreshToken()
        {
            var refreshToken = Request.Cookies["refreshToken"];
            if (string.IsNullOrEmpty(refreshToken)) return BadRequest("Token dibutuhkan!");

            var response = await service.RefreshToken(refreshToken);
            if (!response.Success) return Unauthorized(response);

            SetRefreshTokenCookie(response.Message); // update cookie dengan token baru
            response.Message = "Token diperbarui";

            return Ok(response);
        }

        private void SetRefreshTokenCookie(string token)
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Expires = DateTime.UtcNow.AddDays(7),
                SameSite = SameSiteMode.Strict,
                Secure = true // set true jika https
            };

            Response.Cookies.Append("refreshToken", token, cookieOptions);
        }
    }
}
