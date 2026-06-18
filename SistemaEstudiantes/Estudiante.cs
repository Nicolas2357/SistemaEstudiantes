using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEstudiantes.Entidades
{
    public class Estudiante
    {
        public string Matricula { get; set; }
        public string Nombre { get; set; }
        public int Edad { get; set; }

        public Estudiante()
        {
            Matricula = string.Empty;
            Nombre = string.Empty;
        }

        public Estudiante(string matricula, string nombre, int edad)
        {
            Matricula = matricula;
            Nombre = nombre;
            Edad = edad;
        }

        public string MostrarInformacion()
        {
            return $"Matricula: {Matricula} | Nombre: {Nombre} | Edad: {Edad}";
        }
    }
}