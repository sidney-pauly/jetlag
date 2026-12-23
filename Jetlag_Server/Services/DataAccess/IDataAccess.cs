using jetlag_server.Models;
using Smartin.Jetlag_Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smartin.Jetlag_Server.Services.DataAccess
{
    public interface IDataAccess
    {

        #region Game

        /// <summary>
        /// Creates a new game (sets a new random UUID for
        /// <see cref="GameModel.GameId"/>)
        /// </summary>
        /// <param name="game"></param>
        /// <returns></returns>
        Task CreateGame(GameModel game);

        Task<GameModel?> GetGameByCode(string gameCode);

        Task<GameModel?> GetGame(Guid id);

        #endregion

        #region User

        /// <summary>
        /// Creates a new user
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        Task CreateUser(UserModel user);

        /// <summary>
        /// Returns the user with the provided <paramref name="userID"/>
        /// </summary>
        /// <param name="userID"></param>
        /// <returns></returns>
        Task<UserModel?> TryGetUser(Guid userID);

        /// <summary>
        /// Returns the user with the provided <paramref name="email"/>
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        Task<UserModel?> TryGetUser(string email);

        #endregion

        #region Capture The Flag Templates

        Task  CreateCaptureTheFlagTemplate(CaptureTheFlag_TemplateModel captureTheFlagTempalte);

        Task DeleteCaptureTheFlagTemplate(Guid id);

        Task<CaptureTheFlag_TemplateModel?> GetCaptureTheFlagTemplate(Guid id);

        IAsyncEnumerable<CaptureTheFlag_TemplateModel> ListCaptureTheFlagTemplatesForUser(Guid user);

        #endregion

    }
}
