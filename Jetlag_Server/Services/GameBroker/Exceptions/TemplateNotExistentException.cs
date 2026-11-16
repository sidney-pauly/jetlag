namespace Smartin.Jetlag_Server.Services.GameBroker.Exceptions
{
    public class TemplateNotExistentException : Exception
    {

        public TemplateNotExistentException(string gameId, string templateId)
            : base($"Template {templateId} does not exist for game {gameId}")
        {

        }
    }
}
