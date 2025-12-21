using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP_MetodologiasDeProgramacion_Completo
{
    internal interface EstrategiaComparacion
    {
        bool sosIgual(Alumno a1, Alumno a2);
        bool sosMayor(Alumno a1, Alumno a2);
        bool sosMenor(Alumno a1, Alumno a2);

    }
}