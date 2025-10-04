using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ExaminationSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseController : ControllerBase
    {
        protected int GetCurrentUserId()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                // Using JwtRegisteredClaimNames.Sub for user ID (int)
                var userIdClaim = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                                ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (!string.IsNullOrEmpty(userIdClaim) && int.TryParse(userIdClaim, out int userId))
                {
                    return userId;
                }
            }
            return 0; // رجّع 0 لو مفيش UserId
        }
    }
}
