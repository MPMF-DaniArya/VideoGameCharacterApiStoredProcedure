using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace VideoGameCharacterApi.Controllers
{
    [ApiController]
    public class BaseApiController : ControllerBase
    {
        protected Guid? CurrentUserId
        {
            get
            {
                var claimValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (Guid.TryParse(claimValue, out var guid))
                {
                    return guid;
                }
                return null;
            }
        }
    }
}
