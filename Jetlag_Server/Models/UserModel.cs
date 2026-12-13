namespace Smartin.Jetlag_Server.Models
{
    public class UserModel
    {

        /// <summary>
        /// The id of the user (primary key)
        /// </summary>
        public Guid UserID { get; set; } = Guid.NewGuid();

        /// <summary>
        /// </summary>
        public string Email { get; set; } = "";

        /// <summary>
        /// Name of the user
        /// </summary>
        public string DisplayName { get; set; } = "";

        /// <summary>
        /// Password hashed from the actual password client side
        /// </summary>
        public string PasswordHash { get; set; } = "";

    }
}
