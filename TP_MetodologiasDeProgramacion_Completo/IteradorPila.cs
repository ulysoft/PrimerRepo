using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP_MetodologiasDeProgramacion_Completo
{
    internal class IteradorPila : Iterador
    {
        private int indice;
        private List<Comparable> lista;
        public IteradorPila(Pila p)
        {
            lista = p.getElementos(); //por lo que vi hay varias formas de hacer esto una es que la 
            primero();
        }
        public Comparable actual()
        {
            return lista[indice];
        }

        public bool fin()
        {
            return indice < 0;
        }

        public void primero()
        {
            indice = lista.Count - 1;
        }

        public void siguiente()
        {
            indice--;
        }
    }
}
