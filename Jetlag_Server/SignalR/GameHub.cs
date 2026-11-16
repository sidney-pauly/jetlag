using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Smartin.Jetlag_Server.SignalR
{

    public interface IGameClientMethods
    {
        string SomeMethod();
    }


    public class GameHub : Hub<IGameClientMethods>
    {

        private ILogger _logger;

        /// <summary>
        /// Inject the helper that stores the subscriptions for users
        /// </summary>
        /// <param name="helper"></param>
        /// <param name="context"></param>
        /// <param name="serviceProvider"></param>
        public GameHub(ILogger<GameHub> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// SignalR connection event
        /// </summary>
        /// <returns></returns>
        public override async Task OnConnectedAsync()
        {


            await base.OnConnectedAsync();

        }

        /// <summary>
        /// Used to associate a client ID with 
        /// </summary>
        /// <param name="clientID"></param>
        /// <returns></returns>
        [HubMethodName("SubscribeGame")]
        public Task<bool> SubscribeGame()
        {



            return Task.FromResult(true);

            

            //Context.UserIdentifier.

            //var connectionID = Context.ConnectionId;
            //_helper.IdentifyClient(userID, clientID, connectionID, format);
            //await Clients.Caller.SendAsync("IdentifyClient", userID, clientID, true);
            //return true;
        }

      
    }
}
