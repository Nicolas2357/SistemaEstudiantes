using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEstudiantes.Entidades
{
    public class Grupo
    {
        public string NombreGrupo { get; set; }
        public List<Estudiante> Estudiantes { get; set; }

        public Grupo()
        {
            NombreGrupo = string.Empty;
            Estudiantes = new List<Estudiante>();
        }

        public Grupo(string nombreGrupo)
        {
            NombreGrupo = nombreGrupo;
            Estudiantes = new List<Estudiante>();
        }

        public void AgregarEstudiante(Estudiante estudiante)
        {
            Estudiantes.Add(estudiante);
        }
    }
}