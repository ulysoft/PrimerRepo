using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP_MetodologiasDeProgramacion_Completo
{
    internal interface Comparable
    {
        bool sosIgual(Comparable x);
        bool sosMayor(Comparable x);
        //Devuelve verdadero si el objeto que recibe el mensaje es más grande que el “comparable” recibido por parámetro,
        //devuelve falso en caso contrario
        bool sosMenor(Comparable x);
        //Develve verdadero si el objeto que recibe el mensaje es más chico que el “comparable” recibido por parámetro,
        //devuelve falso en caso contrario
    }
}
