using System;

namespace TP_MetodologiasDeProgramacion_Completo
{
    internal class xLegajo : EstrategiaComparacion
    {
        public bool sosIgual(Alumno a1, Alumno a2)
        {
            return a1.getLegajo() == a2.getLegajo();
        }

        public bool sosMayor(Alumno a1, Alumno a2)
        {
            return a1.getLegajo() > a2.getLegajo();
        }

        public bool sosMenor(Alumno a1, Alumno a2)
        {
            return a1.getLegajo() < a2.getLegajo();
        }
    }
}