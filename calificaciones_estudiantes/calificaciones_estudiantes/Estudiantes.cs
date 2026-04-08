using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace calificaciones_estudiantes
{
    public class Estudiantes
    {
        
        public string Matricula { get; set; }
        public string Nombre { get; set; }
        public string Materia { get; set; }
        public double C1 { get; set; }
        public double C2 { get; set; }
        public double C3 { get; set; }
        public double C4 { get; set; }
        public double Examen { get; set; }

        public double NotaFinal => ((C1 + C2 + C3 + C4) / 4 * 0.7) + (Examen * 0.3);
        public string Clasificacion => NotaFinal >= 90 ? "A" : NotaFinal >= 80 ? "B" : NotaFinal >= 70 ? "C" : "F";

        public string Estado => NotaFinal >= 70 ? "Aprobado" : "Reprobado";
    }
}
