using MongoDB.Bson.Serialization.Attributes;
using Smartin.Jetlag_Server.Models;

namespace Smartin.Jetlag_Server.Services.DataAccess.MongoDB.Models
{
    public class MongoUser
    {

        /// <summary>
        /// The id of the user (primary key)
        /// </summary>
        [BsonId]
        public Guid UserID { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Name of the user
        /// </summary>
        public string UserName { get; set; } = "";

        public string Email { get; set; } = "";

        public string PasswordHash { get; set; } = "";

        public MongoUser() { }

        public MongoUser(UserModel user)
        {
            UserID = user.UserID;
            UserName = user.DisplayName;
            Email = user.Email;
            PasswordHash = user.PasswordHash;
        }

        public UserModel ToUserModel()
        {
            return new() { UserID = UserID, DisplayName = UserName, Email = Email, PasswordHash = PasswordHash };
        }
    }
}
