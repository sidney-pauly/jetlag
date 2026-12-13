using jetlag_server.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using Smartin.Jetlag_Server.Models;
using Smartin.Jetlag_Server.Services.DataAccess.MongoDB.Models;
using Smartin.Jetlag_Server.Services.DataAccess.MongoDB.s;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smartin.Jetlag_Server.Services.DataAccess.MongoDB
{

    /// <summary>
    /// Options for <see cref="MongoDataAccess"/>
    /// </summary>
    public class MongoDataAccessOptions
    {

        /// <summary>
        /// Mongodb connection string
        /// </summary>
        public string ConnectionString { get; set; } = "";

        /// <summary>
        /// Settings for the <see cref="MongoClient"/>
        /// </summary>
        public MongoClientSettings ClientSettings { get; set; } = new();

        /// <summary>
        /// Name of the mongodb database to use
        /// </summary>
        public string DataBaseName { get; set; } = "Jetlag_Game";

    }

    class EnsuredCollection<T>
    {
        object SetupLock = new object();

        Task? SetupTask { get; set; }

        Func<Task> CreateFunc { get; init; }

        Func<IMongoCollection<T>> GetFunc { get; init; }

        ILogger<MongoDataAccess> Logger { get; init; }

        string Name { get; init; }

        public EnsuredCollection(string name, ILogger<MongoDataAccess> logger, Func<Task> createFunc, Func<IMongoCollection<T>> getFunc)
        {
            Name = name;
            Logger = logger;
            CreateFunc = createFunc;
            GetFunc = getFunc;
        }

        private async Task TryCreate()
        {
            try
            {
                await CreateFunc();
                Logger.LogInformation("Created {name} collection", Name);
            }
            catch (MongoCommandException e)
            {
                // 48 is namespace already exists, i.e. the collection already exists
                if (e.Code != 48)
                    throw;
                Logger.LogInformation("Tried to create {Name} collection, but it already exists", Name);
            }
        }

        public async Task<IMongoCollection<T>> GetOrCreate()
        {
            if (SetupTask == null)
            {
                lock (SetupLock)
                {
                    if (SetupTask == null)
                        SetupTask = TryCreate();
                }
            }

            await SetupTask;
            return GetFunc();
        }

    }

    public class MongoDataAccess : IDataAccess
    {

        MongoDataAccessOptions Options { get; set; }

        ILogger<MongoDataAccess> Logger { get; set; }

        MongoClient MongoClient { get; set; }

        IMongoDatabase DB { get; set; }

        #region Collections

        EnsuredCollection<MongoGame> GameCollection { get; init; }

        EnsuredCollection<MongoUser> UserCollection { get; init; }

        EnsuredCollection<MongoCaptureTheFlag_Template> CaptureTheFlagTemplateCollection { get; init; }


        #endregion

        public MongoDataAccess(ILogger<MongoDataAccess> logger, IOptions<MongoDataAccessOptions> options)
        {
            Logger = logger;
            Options = options.Value;

            BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));


            if (Options.ConnectionString == null && Options == null)
                throw new ArgumentException("DataConnectionString or MongoClientSettings must be set");
            if (Options.ClientSettings != null)
                MongoClient = new MongoClient(Options.ClientSettings);
            else
                MongoClient = new MongoClient(Options.ConnectionString);

            DB = MongoClient.GetDatabase(Options.DataBaseName);

            GameCollection = new("Games", logger, CreateGameCollection, () => DB.GetCollection<MongoGame>("Games"));
            UserCollection = new("Users", logger, () => CreateUserCollection(), () => DB.GetCollection<MongoUser>("Users"));
            CaptureTheFlagTemplateCollection = new("CaptureTheFlagTemplates", logger, CreateCaptureTheFlagTemplateCollection, () => DB.GetCollection<MongoCaptureTheFlag_Template>("CaptureTheFlagTemplates"));

        }

        #region Game

        private async Task CreateGameCollection()
        {
            await DB.CreateCollectionAsync("Games");
            var collection = DB.GetCollection<MongoGame>("Games");
            var indexes = await collection.Indexes.ListAsync();

            bool createUserIndex = true;

            while (await indexes.MoveNextAsync())
            {
                foreach (var i in indexes.Current)
                {
                    if (i.Names.Any(n => n == "GameCode_hashed"))
                        createUserIndex = false;
                }
            }

            if (createUserIndex)
            {
                try
                {
                    await collection.Indexes.CreateOneAsync(new CreateIndexModel<MongoGame>(Builders<MongoGame>.IndexKeys.Hashed(g => g.GameCode)));
                }
                catch (Exception e)
                {
                    Logger.LogError("Failed to create code index for Game collection due to exception: {e}", e);
                }
            }
        }

        private async Task CreateUserCollection()
        {
            await DB.CreateCollectionAsync("Users");
            var collection = DB.GetCollection<MongoUser>("Users");
            var indexes = await collection.Indexes.ListAsync();

            bool createEmailIndex = true;

            while (await indexes.MoveNextAsync())
            {
                foreach (var i in indexes.Current)
                {
                    if (i.Names.Any(n => n == "Email"))
                        createEmailIndex = false;
                }
            }

            if (createEmailIndex)
            {
                try
                {
                    await collection.Indexes.CreateOneAsync(new CreateIndexModel<MongoUser>(Builders<MongoUser>.IndexKeys.Ascending(g => g.Email), new() { Unique = true }));
                }
                catch (Exception e)
                {
                    Logger.LogError("Failed to create code index for User collection due to exception: {e}", e);
                }
            }
        }


        public async Task CreateGame(GameModel game)
        {
            var gameCollection = await GameCollection.GetOrCreate();
            await gameCollection.InsertOneAsync(new MongoGame(game));
        }

        public async Task<GameModel?> GetGame(Guid id)
        {
            var gameCollection = await GameCollection.GetOrCreate();
            var res = await gameCollection.FindAsync(Builders<MongoGame>.Filter.Eq(g => g.GameId, id));
            return (await res.FirstOrDefaultAsync())?.ToModel();
        }

        public async Task<GameModel?> GetGameByCode(string gameCode)
        {
            var gameCollection = await GameCollection.GetOrCreate();
            var res = await gameCollection.FindAsync(Builders<MongoGame>.Filter.Eq(g => g.GameCode, gameCode));
            return (await res.FirstOrDefaultAsync())?.ToModel();
        }

        public async IAsyncEnumerable<GameModel> ListGames()
        {
            var gameCollection = await GameCollection.GetOrCreate();
            var findResult = await gameCollection.FindAsync(Builders<MongoGame>.Filter.Empty);
            while(await findResult.MoveNextAsync())
                foreach (var c in findResult.Current)
                    yield return c.ToModel();
        }

        #endregion

        #region User

        public async Task CreateUser(UserModel user)
        {
            var userCollection = await UserCollection.GetOrCreate();
            await userCollection.InsertOneAsync(new(user));
        }

        public async Task<UserModel?> TryGetUser(Guid userID)
        {
            var userCollection = await UserCollection.GetOrCreate();
            var result = await userCollection.FindAsync(Builders<MongoUser>.Filter.Eq(m => m.UserID, userID));
            return (await result.FirstOrDefaultAsync())?.ToUserModel();
        }

        public async Task<UserModel?> TryGetUser(string email)
        {
            var userCollection = await UserCollection.GetOrCreate();
            var result = await userCollection.FindAsync(Builders<MongoUser>.Filter.Eq(m => m.Email, email));
            return (await result.FirstOrDefaultAsync())?.ToUserModel();
        }

        #endregion

        #region Capture The Flag Templates

        private async Task CreateCaptureTheFlagTemplateCollection()
        {
            await DB.CreateCollectionAsync("CaptureTheFlagTemplates");
            var collection = DB.GetCollection<MongoCaptureTheFlag_Template>("CaptureTheFlagTemplates");
            var indexes = await collection.Indexes.ListAsync();

            bool createUserIndex = true;

            while(await indexes.MoveNextAsync())
            {
                foreach(var i in indexes.Current)
                {
                    if (i.Names.Any(n => n == "OwningUser_hashed"))
                        createUserIndex = false;
                }
            }

            if (createUserIndex)
            {
                try
                {
                    await collection.Indexes.CreateOneAsync(new CreateIndexModel<MongoCaptureTheFlag_Template>(Builders<MongoCaptureTheFlag_Template>.IndexKeys.Hashed("OwningUser")));
                }
                catch (Exception e)
                {
                    Logger.LogError("Failed to create user index for CaptureTheFlagTemplates collection due to exception: {e}", e);
                }
            }
        }

        public async Task CreateCaptureTheFlagTempalte(CaptureTheFlag_TemplateModel captureTheFlagTempalte)
        {
            var collection = await CaptureTheFlagTemplateCollection.GetOrCreate();
            await collection.InsertOneAsync(new(captureTheFlagTempalte));
        }

        public async Task DeleteCaptureTheFlagTemplate(Guid id)
        {
            var collection = await CaptureTheFlagTemplateCollection.GetOrCreate();
            await collection.DeleteOneAsync(Builders<MongoCaptureTheFlag_Template>.Filter.Eq("Id", id));
        }

        public async Task<CaptureTheFlag_TemplateModel?> GetCaptureTheFlagTemplate(Guid id)
        {
            var collection = await CaptureTheFlagTemplateCollection.GetOrCreate();
            var res = await collection.FindAsync(Builders<MongoCaptureTheFlag_Template>.Filter.Eq(t => t.Id, id));
            return (await res.FirstOrDefaultAsync())?.ToModel();
        }


        public async IAsyncEnumerable<CaptureTheFlag_TemplateModel> ListCaptureTheFlagTemplatesForUser(Guid user)
        {
            var collection = await CaptureTheFlagTemplateCollection.GetOrCreate();

            var result = await collection.FindAsync(Builders<MongoCaptureTheFlag_Template>.Filter.Eq("OwningUser", user));

            while (await result.MoveNextAsync())
                foreach (var r in result.Current)
                    yield return r.ToModel();
        }

        #endregion
    }
}
