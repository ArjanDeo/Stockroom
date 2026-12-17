using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Stockroom.DataAccess.Models.Account;

namespace Stockroom.API.Controllers
{
    [ApiController]
    [Route("api/account")]
    [Authorize]
    public class AccountController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager) : ControllerBase
    {
        private readonly UserManager<IdentityUser> _userManager = userManager;
        private readonly SignInManager<IdentityUser> _signInManager = signInManager;

        // GET /api/account/me
        [HttpGet("me")]
        [Produces("application/json")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CurrentUserModel))]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetCurrentUser()
        {
            IdentityUser? user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            IList<string> roles = await _userManager.GetRolesAsync(user);
            return Ok(new CurrentUserModel
            {
                Id = user.Id,
                Email = user.Email ?? "",
                Roles = [.. roles]
            });
        }

        // POST /api/account/logout
        [HttpPost("logout")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return NoContent();
        }
    }
}
