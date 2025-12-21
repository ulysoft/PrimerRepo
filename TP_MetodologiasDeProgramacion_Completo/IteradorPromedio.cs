using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP_MetodologiasDeProgramacion_Completo
{
    internal class IteradorPromedio : Iterador
    {
        //private int indice;
        private Alumno alumnoPromedio;
        private Iterador iteradorInterno;
        //private Comparable Actual;
        public IteradorPromedio(Iterador cualquiera, Alumno ChicxReferencia)
        {

            this.iteradorInterno = cualquiera;
            this.alumnoPromedio = ChicxReferencia;
            iteradorInterno.primero();

        }
        public Comparable actual()
        {
            return iteradorInterno.actual();
        }

        public bool fin()
        {
            return iteradorInterno.fin();
        }

        public void primero()
        {
            iteradorInterno.primero();
            filtrar();
        }

        public void siguiente()
        {
            iteradorInterno.siguiente();
            filtrar();
        }

        public void filtrar()
        {
            while(!iteradorInterno.fin() && !iteradorInterno.actual().sosMayor(alumnoPromedio))
            {
                iteradorInterno.siguiente();
            }
        }
    }
}
