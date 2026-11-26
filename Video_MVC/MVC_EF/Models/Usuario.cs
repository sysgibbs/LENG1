
using System.ComponentModel.DataAnnotations;

namespace MVC_EF.Models
{
    public class Usuario
    {
        [Key]
        public int Id_Usuario {get; set;}
        public string? Nombre {get; set;} = string.Empty;
        public int Edad {get; set;}
    }
}
