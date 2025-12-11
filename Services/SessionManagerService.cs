using System.Collections.Generic;
using System.Text.Json;
using TodoWithSRPAndDIP.Models;

namespace TodoWithSRPAndDIP.Services
{
    public class SessionManagerService : ISessionManagerService
    {
        public void Add( string key, object  obj, HttpContext context)
        {
            string chaine = JsonSerializer.Serialize(obj);
            context.Session.SetString(key, chaine);
        }

        // AJOUTER CETTE NOUVELLE MÉTHODE
        public List<Todo> GetTodos(HttpContext context)
        {
            var todosJson = context.Session.GetString("todos");

            if (string.IsNullOrEmpty(todosJson))
            {
                return new List<Todo>(); // Retourne une liste vide
            }

            return JsonSerializer.Deserialize<List<Todo>>(todosJson) ?? new List<Todo>();
        }

        internal void Add(List<Todo> todos, HttpContext httpContext)
        {
            throw new NotImplementedException();
        }
    }
}