using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP_MetodologiasDeProgramacion_Completo
{
    internal class Cola : Coleccionable, Agregado
    {
        private List<Comparable> items;
        public Cola()
        {
            items = new List<Comparable>();
        }
        public Iterador crearIterador()
        {
            return new IteradorCola(this);
        }
        public List<Comparable> getItems()
        {
            return items;
        }
        public void encolar(Comparable c)
        {
            items.Add(c);
        }
        public Comparable desencolar()
        {
            Comparable aux = items[0];
            items.RemoveAt(0);
            return aux;
        }
        public Comparable tope()
        {
            return items[0];
        }
        public bool estaVacia()
        {
            return items.Count == 0;
        }

        public int cuantos()
        {
            return items.Count;
        }

        public Comparable minimo()
        {
            Comparable auxChiquito = items[0];
            foreach (Comparable item in items)
            {
                if (item.sosMenor(auxChiquito))
                {
                    auxChiquito = item;
                }
            }
            return auxChiquito;
        }

        public Comparable maximo()
        {
            Comparable auxGrandote = items[0];
            foreach (Comparable item in items)
            {
                if (item.sosMayor(auxGrandote))
                {
                    auxGrandote = item;
                }
            }
            return auxGrandote;
        }

        public void agregar(Comparable otro)
        {
            encolar(otro);
        }

        public bool contiene(Comparable otro)
        {
            foreach (Comparable item in items)
            {
                if (item.sosIgual(otro))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
