using MVC_WebAPP.Models;

namespace MVC_WebAPP.Data
{
    public static class Datos
    {
        public static List<Estudiante> Estudiantes = new List<Estudiante>
        {
            new Estudiante { Cedula = 123456, Nombre = "Juan Perez", Edad = 20 },
            new Estudiante { Cedula = 789012, Nombre = "Maria Gomez", Edad = 22 },
            new Estudiante { Cedula = 345678, Nombre = "Carlos Rodriguez", Edad = 19 }
        };
    }
}
