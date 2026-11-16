using Microsoft.AspNetCore.Mvc;
using Smartin.Jetlag_Server.Middleware;
using Smartin.Jetlag_Server.Models;
using Smartin.Jetlag_Server.Services.DataAccess;

namespace Smartin.Jetlag_Server.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {

        IDataAccess DA { get; set; }

        public UserController(IDataAccess dataAccess)
        {
            DA = dataAccess;
        }

        [HttpPost("create")]
        [MiddlewareFilter(typeof(TryAuthMiddlewareBuilder))]
        public async Task<ActionResult> CreateUser([FromBody] UserCreateModel user)
        {

            var currentUser = Request.HttpContext.TryGetUser();

            if(currentUser != null)
            {
                return Unauthorized("Can only create a new user if not currently logged in");
            }    

            UserModel res = new() { UserName = user.UserName };
            await DA.CreateUser(res);
            return Ok(res);
        }
    }
}
