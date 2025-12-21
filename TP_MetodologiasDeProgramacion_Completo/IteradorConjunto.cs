using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP_MetodologiasDeProgramacion_Completo
{
    internal class IteradorConjunto : Iterador
    {
        private int indice;
        private List<Comparable> lista;
        public IteradorConjunto(Conjunto conjunto)
        {
            lista = conjunto.getItems();
            primero();
        }
        public Comparable actual()
        {
            return lista[indice];
        }

        public bool fin()
        {
            return indice >= lista.Count;
        }

        public void primero()
        {
            indice = 0;
        }

        public void siguiente()
        {
            indice++;
        }
    }
}
