using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP_MetodologiasDeProgramacion_Completo
{
    internal class Alumno : Persona
    {
        private EstrategiaComparacion estrategia;
        private int legajo, promedio; //NOTA: promedio podría ser float u otro tipo pero siento que es complicarse
        public Alumno(string nombre, int dni, int legajo, int promedio) : base(nombre, dni)
        {
            this.legajo= legajo;
            this.promedio = promedio;
            this.estrategia=new xLegajo(); //Estrategia de comparacion por defecto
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
            //return this.promedio == ((Alumno)x).getPromedio();
            return estrategia.sosIgual(this, (Alumno)x);
        }
        public override bool sosMayor(Comparable x)
        {
            return estrategia.sosMayor(this, (Alumno)x);
            //return this.promedio > ((Alumno)x).promedio;
        }
        public override bool sosMenor(Comparable x)
        {
            return estrategia.sosMenor(this, (Alumno)x);
            //return this.promedio < ((Alumno)x).promedio;
        }
        public void cambiarEstrategia(EstrategiaComparacion otra)
        {
            this.estrategia=otra;
        }
    }
}
