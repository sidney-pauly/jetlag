namespace Smartin.Jetlag_Server.Models
{
    public class UserModel
    {

        /// <summary>
        /// The id of the user (primary key)
        /// </summary>
        public Guid UserID { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Name of the user
        /// </summary>
        public string UserName { get; set; } = "";

    }
}
