using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP_MetodologiasDeProgramacion_Completo
{
    internal class ColeccionMultiple : Coleccionable
    {
        private Pila p;
        private Cola c;
        public ColeccionMultiple(Pila p, Cola c)
        {
            this.p = p;
            this.c = c;
        }

        public void agregar(Comparable otro)
        {
            throw new NotImplementedException();
        }

        public bool contiene(Comparable otro)
        {
            return p.contiene(otro) || c.contiene(otro);
        }

        public int cuantos()
        {
            return p.cuantos() + c.cuantos();
        }

        public Comparable maximo()
        {
            Comparable pilaMax=p.maximo();
            Comparable colaMax = c.maximo();
            if (colaMax.sosMayor(pilaMax))
            {
                return colaMax;
            }
            return pilaMax;
        }

        public Comparable minimo()
        {
            Comparable miniPila= p.minimo();
            Comparable miniCola= c.minimo();
            if (miniCola.sosMenor(miniPila))
            {
                return miniCola;
            }
            return miniPila;
        }
    }
}
