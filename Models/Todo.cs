using System.ComponentModel.DataAnnotations;
using TodoWithSRPAndDIP.Enums;

namespace TodoWithSRPAndDIP.Models
{
    public class Todo //classe de stockage 
    {
        //pourquoi dans le dossier models
        //dans ce tp on n'a pas  BD  la seule source c'est la session

        
        public string Libelle { get; set; }

      
        public string Description { get; set; }

       
        public DateTime DateLimite { get; set; }

   
        public State Statut { get; set; }




    }
}
