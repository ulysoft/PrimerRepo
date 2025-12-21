using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP_MetodologiasDeProgramacion_Completo
{
    internal class Pila : Coleccionable, Agregado
    {
        private List<Comparable> elementos;
        public Pila()
        {
            elementos = new List<Comparable>();
        }

        public Iterador crearIterador()
        {
            return new IteradorPila(this);
        }

        public void apilar(Comparable c)
        {
            elementos.Add(c);
        }
        public Comparable desapilar()
        {
            Comparable aux = elementos[elementos.Count - 1];
            elementos.RemoveAt(elementos.Count - 1);
            return aux;
        }
        public Comparable tope()
        {
            return elementos[elementos.Count - 1];
        }
        public bool estaVacia()
        {
            return elementos.Count == 0;
        }

        public List<Comparable> getElementos()
        {
            return elementos;
        }

        public int cuantos()
        {
            return elementos.Count;
        }

        public Comparable minimo()
        {
            Comparable auxChiquito = elementos[0];
            
            foreach (Comparable i in elementos)
            {
                if (i.sosMenor(auxChiquito))
                {
                    auxChiquito = i;
                }
            }
            return auxChiquito;
        }

        public Comparable maximo()
        {
            Comparable auxGrandote= elementos[0];
            foreach (Comparable i in elementos)
            {
                if (i.sosMayor(auxGrandote))
                {
                    auxGrandote = i;
                }
            }
            return auxGrandote;
        }

        public void agregar(Comparable otro)
        {
            this.apilar(otro);
        }

        public bool contiene(Comparable otro)
        {
            foreach (Comparable i in elementos)
            {
                if (i.sosIgual(otro))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
