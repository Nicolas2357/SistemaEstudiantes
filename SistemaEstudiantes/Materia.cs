using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEstudiantes.Entidades
{
    public class Materia
    {
        public string Clave { get; set; }
        public string NombreMateria { get; set; }
        public int Creditos { get; set; }

        public Materia()
        {
            Clave = string.Empty;
            NombreMateria = string.Empty;
        }

        public Materia(string clave, string nombreMateria, int creditos)
        {
            Clave = clave;
            NombreMateria = nombreMateria;
            Creditos = creditos;
        }

        public string MostrarInformacion()
        {
            return $"Clave: {Clave} | Materia: {NombreMateria} | Creditos: {Creditos}";
        }
    }
}