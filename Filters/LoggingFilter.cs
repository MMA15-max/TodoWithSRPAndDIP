using Microsoft.AspNetCore.Mvc.Filters;
using System.Text;

namespace TodoWithSRPAndDIP.Filters
{
    public class LoggingFilter : Attribute, IActionFilter
    {
        private readonly string _logFilePath;

        public LoggingFilter()
        {
            // Chemin plus propre dans wwwroot
            _logFilePath = Path.Combine(Directory.GetCurrentDirectory(),
                                        "wwwroot", "logs", "actions.log");

            // Créer le dossier si nécessaire
            var logDir = Path.GetDirectoryName(_logFilePath);
            if (!Directory.Exists(logDir))
            {
                Directory.CreateDirectory(logDir);
            }
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            LogAction(context, "Début");
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            LogAction(context, "Fin");
        }

        private void LogAction(FilterContext context, string phase)
        {
            try
            {
                var logMessage = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - " +
                               $"{context.HttpContext.Session.GetString("UserLogin") ?? "Anonyme"} - " +
                               $"{context.RouteData.Values["controller"]} - " +
                               $"{context.RouteData.Values["action"]} ({phase})\n";

                File.AppendAllText(_logFilePath, logMessage);
            }
            catch (Exception ex)
            {
                // En cas d'erreur de log, on peut logguer ailleurs
                Console.WriteLine($"Erreur de journalisation: {ex.Message}");
            }
        }
    }
}