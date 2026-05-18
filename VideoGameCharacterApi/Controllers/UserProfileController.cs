using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using VideoGameCharacterApi.Services.Interfaces;

namespace VideoGameCharacterApi.Controllers
{
    [Authorize]
    [Route("profile")]
    [ApiController]
    public class UserProfileController(IAuthService authService) : BaseApiController
    {
        [HttpGet]
        public async Task<IActionResult> GetMyProfile()
        {
            // ambil id dari claims jwt yang sedang login
            if (CurrentUserId == null) return Unauthorized("Anda tidak diizinkan untuk akses data ini.");

            // panggil service ambil data
            var profile = await authService.GetUserProfile(CurrentUserId.Value);

            if (profile is null) return NotFound("User tidak ditemukan.");

            return Ok(profile);
        }
    }
}
