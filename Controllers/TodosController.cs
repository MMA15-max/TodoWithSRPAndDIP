using Microsoft.AspNetCore.Mvc;
using TodoWithSRPAndDIP.Filters;
using TodoWithSRPAndDIP.Mappers;
using TodoWithSRPAndDIP.Services;
using TodoWithSRPAndDIP.ViewModels;

[AuthenticationFilter] // Vérifie que l’utilisateur est connecté
[ThemeFilter]          // Injecte le thème depuis le cookie
[LoggingFilter]        // Log chaque action dans un fichier texte
public class TodosController : Controller
{
    private readonly SessionManagerService _session;

    // Injection de dépendance pour le service de session
    public TodosController(SessionManagerService session)
    {
        _session = session;
    }

    public IActionResult Index()
    {
        // Récupérer la liste des todos depuis la session
        var todos = _session.GetTodos(HttpContext);
        return View(todos);
    }

    public IActionResult Add()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Add(TodoAddVM vm)
    {
        if (!ModelState.IsValid)
        {
            return View();
        }

        var todos = _session.GetTodos(HttpContext);

        // Ajouter le nouveau todo
        var todo = TodoMapper.GetTodoFromTodoAddVM(vm);
        todos.Add(todo);

        _session.Add(todos, HttpContext);
        return RedirectToAction(nameof(Index));
    }
}
