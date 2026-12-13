using Microsoft.AspNetCore.Mvc;
using Smartin.Jetlag_Server.Middleware;
using Smartin.Jetlag_Server.Models;
using Smartin.Jetlag_Server.Services.DataAccess;

namespace Smartin.Jetlag_Server.Controllers
{

    public class LoginResult
    {

        public string Token { get; set; } = "";

        public string RefreshToken { get; set; } = "";
    }

    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {

        IDataAccess DA { get; init; }

        JWTService JWTService { get; init; }

        public UserController(IDataAccess dataAccess, JWTService jwt)
        {
            DA = dataAccess;
            JWTService = jwt;
        }

        [HttpPost("create")]
        [MiddlewareFilter(typeof(TryAuthMiddlewareBuilder))]
        public async Task<ActionResult<LoginResult>> Register([FromBody] UserCreateModel user)
        {

            var currentUser = Request.HttpContext.TryGetUser();

            if (currentUser != null)
            {
                return Unauthorized("Can only create a new user if not currently logged in");
            }

            UserModel daUser = new()
            {
                DisplayName = user.DisplayName,
                Email = user.Email,
                PasswordHash = user.PasswordHash
            };

            await DA.CreateUser(daUser);

            return Ok(new LoginResult { Token = JWTService.CreateJWTToken(daUser) });
        }
    }
}
