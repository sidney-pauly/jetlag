using Smartin.Jetlag_Server.Models;
using Smartin.Jetlag_Server.Services.DataAccess;
using Smartin.Jetlag_Server.Services.DataAccess.MongoDB.s;
using Smartin.Jetlag_Server.Services.GameBroker.Exceptions;

namespace Smartin.Jetlag_Server.Services.GameBroker
{

    public class UserState
    {
        public Guid Id { get; init; }

        public string Name { get; init; } = "";

        public double Lat { get; set; }

        public double Lng { get; set; }

        /// <summary>
        /// The time until the user is cuaght.
        /// <br/>
        /// If <c>null</c> user wasn't caught
        /// </summary>
        public DateTimeOffset? CaughtUntil { get; set; }

        public int Coins { get; set; }

        public Guid CurrentCardID { get; set; }

        public HashSet<FlagState> PickedUpFlags { get; init; } = new();

        public HashSet<Guid> BoughtTowers { get; init; } = new();

        public DateTimeOffset LastCommunication { get; set; }

        public UserState(UserModel userModel)
        {
            Id = userModel.UserID;
            Name = userModel.DisplayName;
        }

    }

    public class TeamState
    {
        public Guid Id { get; init; }

        public Dictionary<Guid, UserState> Users { get; init; } = new();

        public Dictionary<Guid, FlagState> Flags { get; init; } = new();

        public TeamState(Guid id, CaptureTheFlagTemplate_TeamModel teamModel)
        {
            Id = id;
        }
        

    }

    public class FlagState
    {

        public Guid Id { get; init; }

        public TeamState Team { get; set; }

        public UserState? PickedUpBy { get; set; }

        public bool FlagScored { get; set; }

        public double? Lat { get; set; }

        public double? Lng { get; set; }


        public FlagState(Guid id, CaptureTheFlagTemplate_FlagModel flagModel, TeamState team)
        {
            Lat = flagModel.Lat;
            Lng = flagModel.Lng;
            Id = id;
            Team = team;
            team.Flags.Add(id, this);
        }

    }

    public class GameState
    {

        /// <summary>
        /// Counter of which version of the state this is.
        /// Can be uesed for synchronization. Only incremented
        /// for important data updates (i.e. ignored for continuous
        /// position updates)
        /// </summary>
        public long CriticalDataVersion { get; set; } = 0;

        public Guid GameId { get; set; }

        public Dictionary<Guid, TeamState> Teams = new();

        public Dictionary<Guid, UserState> Users = new();

        public Dictionary<Guid, FlagState> Flags = new();
    }

    public class GameBroker
    {
        private GameState State { get; set; } = new();

        private IDataAccess DA { get; set; }

        private Task SetupTask { get; set; }

        #region Events

        public event EventHandler? UsersChanged;


        #endregion

        public GameBroker(Guid gameId, IDataAccess da)
        {
            DA = da;
            State.GameId = gameId;
            SetupTask = Setup();
        }

        public async Task Setup()
        {
            var game = await DA.GetGame(State.GameId);

            if (game == null)
                throw new Exception($"No game in the database with {State.GameId}");

            var template = await DA.GetCaptureTheFlagTemplate(game.TemplateId);

            if (template == null)
                throw new TemplateNotExistentException(State.GameId.ToString(), game.TemplateId.ToString());

            foreach (var team in template.Teams)
                State.Teams.Add(team.Key, new(team.Key, team.Value));

            foreach (var flag in template.Flags)
                State.Flags.Add(flag.Key, new(flag.Key, flag.Value, State.Teams[flag.Value.Team]));

            State.CriticalDataVersion++;

        }
        
        public async ValueTask<UserJoiningErrors?> JoinGame(UserModel user, Guid team)
        {
            if(SetupTask.Status != TaskStatus.RanToCompletion)
                await SetupTask;

            if (State.Users.ContainsKey(user.UserID))
                return UserJoiningErrors.AlreadyJoined;

            lock (State)
            {
                if (State.Users.ContainsKey(user.UserID))
                    return UserJoiningErrors.AlreadyJoined;

                State.Users.Add(user.UserID, new(user));
                State.CriticalDataVersion++;
            }

            var localEventCopy = UsersChanged;
            localEventCopy?.Invoke(this, new EventArgs());

            return null;

        }



    }
}
