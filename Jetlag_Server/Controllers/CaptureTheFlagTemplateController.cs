using jetlag_server.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Smartin.Jetlag_Server.Middleware;
using Smartin.Jetlag_Server.Models;
using Smartin.Jetlag_Server.Services.DataAccess;

namespace Smartin.Jetlag_Server.Controllers
{
    [Route("api/template")]
    [ApiController]
    [MiddlewareFilter(typeof(RequireAuthMiddlewareBuilder))]
    public class CaptureTheFlagTemplateController : ControllerBase
    {

        IDataAccess DA { get; set; }

        public CaptureTheFlagTemplateController(IDataAccess dataAccess)
        {
            DA = dataAccess;
        }

        [HttpPost("create")]
        public async Task<Results<Ok, BadRequest<string>>> CreateTemplate([FromBody] CaptureTheFlag_TemplateModel template)
        {
            var user = Request.HttpContext.TryGetUser()!;
            template.OwningUser = user.UserID;
            
            if(template.Id == Guid.Empty)
                return TypedResults.BadRequest("Template id cannot be empty ");

            await DA.CreateCaptureTheFlagTemplate(template);


            return TypedResults.Ok();
        }

        [HttpGet("get/{id}")]
        public async Task<CaptureTheFlag_TemplateModel?> Get([FromRoute] Guid id)
        {
            return await DA.GetCaptureTheFlagTemplate(id);
        }

        [HttpGet("get_all")]
        public async IAsyncEnumerable<CaptureTheFlag_TemplateModel> GetAllTemplates()
        {
            var user = Request.HttpContext.TryGetUser()!;

            var games = DA.ListCaptureTheFlagTemplatesForUser(user.UserID);
            var asyncEnumerator = games.GetAsyncEnumerator();
            while(await asyncEnumerator.MoveNextAsync())
                yield return asyncEnumerator.Current;
        }
    }
}
