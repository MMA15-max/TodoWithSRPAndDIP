using TodoWithSRPAndDIP.Models;
using TodoWithSRPAndDIP.ViewModels;

namespace TodoWithSRPAndDIP.Mappers
{
    public class TodoMapper
    {//mappage  entre les classes
        public static Todo GetTodoFromTodoAddVM(TodoAddVM vm)
        {
            //Todo todo = new Todo();

            //todo.Libelle = vm.Libelle;
            //todo.DateLimite = vm.DateLimite;
            //todo.Statut = vm.Statut;
            //todo.Description = vm.Description;

            //return todo;
            //instansiation  linéaire  pas de relation avec single résponsabilité 
             return new Todo
            {
                Libelle = vm.Libelle,
                DateLimite = vm.DateLimite,
                Statut = vm.Statut,
                Description = vm.Description
            };
        }

       
    }
}
