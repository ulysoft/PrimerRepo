using System;

namespace TP_MetodologiasDeProgramacion_Completo
{
    internal class xDNI : EstrategiaComparacion
    {
        public bool sosIgual(Alumno a1, Alumno a2)
        {
            return a1.getDNI() == a2.getDNI();
        }

        public bool sosMayor(Alumno a1, Alumno a2)
        {
            return a1.getDNI() > a2.getDNI();
        }

        public bool sosMenor(Alumno a1, Alumno a2)
        {
            return a1.getDNI() < a2.getDNI();
        }
    }
}