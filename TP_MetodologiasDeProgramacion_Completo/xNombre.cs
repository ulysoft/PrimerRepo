using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP_MetodologiasDeProgramacion_Completo
{
    internal class xNombre : EstrategiaComparacion
    {
        public bool sosIgual(Alumno a1, Alumno a2)
        {
            if (a1.getNombre().Length != a2.getNombre().Length)
            {
                return false;
            }
            for (int i = 0; i < a1.getNombre().Length; i++)
            {
                if (a1.getNombre()[i] != a2.getNombre()[i])
                {
                    return false;
                }
            }
            return true;
        }

        public bool sosMayor(Alumno a1, Alumno a2)
        {
            return a1.getNombre().Length > a2.getNombre().Length;
        }

        public bool sosMenor(Alumno a1, Alumno a2)
        {
            return a1.getNombre().Length < a2.getNombre().Length;
        }
    }
}