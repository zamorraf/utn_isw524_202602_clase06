using System.ComponentModel.DataAnnotations;

namespace MVC_WebAPP.Models
{
    public class Estudiante
    {

        [Display(Name = "Cédula")]
        public int Cedula { get; set; }
        [Display(Name = "Nombre Completo")]
        public string? Nombre { get; set; }

        [Display(Name = "Edad")]
        [DisplayFormat(DataFormatString = "{0:N0}", ApplyFormatInEditMode = true)]
        public int Edad { get; set; }
    }
}
