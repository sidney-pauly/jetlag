using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace jetlag_server.Models
{

    public enum GameModes
    {
        CaptureTheFlag
    }

    public class GameModel
    {

        /// <summary>
        /// Id of the game (primary key)
        /// </summary>
        public Guid GameId { get; set; } = Guid.NewGuid();

        /// <summary>
        /// The code to join the game
        /// </summary>
        public string GameCode { get; set; } = "";

        /// <summary>
        /// The game mode
        /// </summary>
        public GameModes GameMode { get; set; }

        /// <summary>
        /// The id of the template that contains the initial game
        /// objects and configuration
        /// </summary>
        public Guid TemplateId { get; set; }

        /// <summary>
        /// Time the game was created
        /// </summary>
        public DateTimeOffset CreateTime { get; set; }


    }
}
