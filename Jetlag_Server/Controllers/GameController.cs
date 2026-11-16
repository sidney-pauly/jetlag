using jetlag_server.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Smartin.Jetlag_Server.Middleware;
using Smartin.Jetlag_Server.Models;
using Smartin.Jetlag_Server.Services.DataAccess;
using Smartin.Jetlag_Server.Services.GameBroker;
using System.Text;
using System.Text.Encodings.Web;

namespace Smartin.Jetlag_Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [MiddlewareFilter(typeof(RequireAuthMiddlewareBuilder))]
    public class GameController : ControllerBase
    {

        IDataAccess DA { get; set; }

        GameBrokerProvider GameBrokerProvider { get; set; }

        public GameController(IDataAccess dataAccess, GameBrokerProvider gameBrokerProvider)
        {
            DA = dataAccess;
            GameBrokerProvider = gameBrokerProvider;
        }

        [HttpPost("create")]
        public async Task<string> CreateGame([FromBody] CreateGameModel game)
        {

            Guid gameID = game.GameId;
            string gameCode = UrlEncoder.Default.Encode(Convert.ToBase64String(gameID.ToByteArray().AsSpan(0, 12)));

            var gameModel = new GameModel()
            {
                GameId = gameID,
                GameCode = gameCode,
                TemplateId = game.TemplateId,
                CreateTime = DateTimeOffset.UtcNow,
            };

            await DA.CreateGame(gameModel);

            return gameCode;
        }

        [HttpGet("get_by_code/{code}")]
        public async Task<GameModel?> GetGameByCode([FromRoute] string code)
        {
            return await DA.GetGameByCode(code);
        }

        [HttpGet("join_game/{gameId}/{team}")]
        public async Task<ActionResult> JoinGame([FromRoute] Guid gameId, [FromRoute] Guid team)
        {
            var gameBroker = GameBrokerProvider.GetGameBrokerForGame(gameId);

            await gameBroker.JoinGame(HttpContext.TryGetUser()!, team);

            return Ok();
        }
    }
}
