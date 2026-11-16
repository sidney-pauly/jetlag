using jetlag_server.Models;
using MongoDB.Bson.Serialization.Attributes;

namespace Smartin.Jetlag_Server.Services.DataAccess.MongoDB.Models
{

    /// <summary>
    /// DB model for <see cref="GameModel"/>
    /// </summary>
    public class MongoGame
    {
        /// <summary>
        /// Id of the game (primary key)
        /// </summary>
        [BsonId]
        public Guid GameId { get; set; } = Guid.NewGuid();

        public string GameCode { get; set; } = "";

        public GameModes GameMode { get; set; }

        public Guid TemplateId { get; set; }

        /// <summary>
        /// Time the game was created
        /// </summary>
        public DateTimeOffset CreateTime { get; set; }

        public MongoGame() { }

        public MongoGame(GameModel game)
        {
            GameId = game.GameId;
            GameCode = game.GameCode;
            GameMode = game.GameMode;
            TemplateId = game.TemplateId;
            CreateTime = game.CreateTime;
        }

        public GameModel ToModel()
        {
            return new GameModel { 
                GameId = GameId,
                GameCode = GameCode,
                GameMode = GameMode,
                TemplateId = TemplateId,
                CreateTime = CreateTime
            };
        }
    }
}
