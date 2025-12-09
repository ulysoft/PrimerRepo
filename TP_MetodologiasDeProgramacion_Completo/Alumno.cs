using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP_MetodologiasDeProgramacion_Completo
{
    internal class Alumno : Persona
    {
        private int legajo, promedio; //NOTA: promedio podría ser float u otro tipo pero siento que es sobrecomplicarse
        public Alumno(string nombre, int dni, int legajo, int promedio) : base(nombre, dni)
        {
            this.legajo= legajo;
            this.promedio = promedio;
        }
        public int getLegajo()
        {
            return legajo;
        }
        public int getPromedio()
        {
            return promedio;
        }
        public override string ToString()
        {
            return string.Format("{0}({1}) Nro.Legajo:{2} Promedio:{3}", this.getNombre(), this.getDNI(), legajo, promedio);
        }
        public override bool sosIgual(Comparable x)
        {
            return this.promedio == ((Alumno)x).getPromedio();
        }
        public override bool sosMayor(Comparable x)
        {
            return this.promedio > ((Alumno)x).promedio;
        }
        public override bool sosMenor(Comparable x)
        {
            return this.promedio < ((Alumno)x).promedio;
        }
    }
}
