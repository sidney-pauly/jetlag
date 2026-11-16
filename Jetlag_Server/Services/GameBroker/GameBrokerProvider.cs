using Smartin.Jetlag_Server.Services.DataAccess;
using System.Collections.Concurrent;

namespace Smartin.Jetlag_Server.Services.GameBroker
{
    public class GameBrokerProvider
    {

        public ConcurrentDictionary<Guid, GameBroker> GameBrokers { get; set; } = new();

        IDataAccess DA { get; set; }

        public GameBrokerProvider(IDataAccess da)
        {
            DA = da;
        }

        public GameBroker GetGameBrokerForGame(Guid gameId)
        {
            return GameBrokers.GetOrAdd(gameId, id => new GameBroker(id, DA));
        }
    }
}
