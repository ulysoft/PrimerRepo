using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP_MetodologiasDeProgramacion_Completo
{
    internal class Conjunto : Coleccionable, Agregado
    {
        private List<Comparable> items;
        public Conjunto()
        {
            items = new List<Comparable>();
        }
        public bool pertenece(Comparable elemento)
        {
            foreach (Comparable item in items)
            {
                if (item.sosIgual(elemento))
                {
                    return true;
                }
            }
            return false;
        }
        public void agregar(Comparable elemento)
        {
            if (!this.pertenece(elemento))
            {
                items.Add(elemento);
            }
        }

        public int cuantos()
        {
            return items.Count;
        }

        public Comparable minimo()
        {
            Comparable auxChico = items[0];
            foreach (Comparable item in items)
            {
                if (item.sosMenor(auxChico))
                {
                    auxChico = item;
                }
            }
            return auxChico;
        }

        public Comparable maximo()
        {
            Comparable auxGrande = items[0];
            foreach(Comparable item in items)
            {
                if (item.sosMayor(auxGrande))
                {
                    auxGrande = item;
                }
            }
            return auxGrande;
        }

        public bool contiene(Comparable otro)
        {
            return pertenece(otro);
        }

        public Iterador crearIterador()
        {
            return new IteradorConjunto(this);
        }
        public List<Comparable> getItems()
        {
            return items;
        }
    }
}
