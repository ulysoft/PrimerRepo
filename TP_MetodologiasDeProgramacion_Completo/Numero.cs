using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP_MetodologiasDeProgramacion_Completo
{
    internal class Numero : Comparable
    {
        private int valor;

        public Numero(int valor)
        {
            this.valor = valor;
        }
        public int getValor()
        {
            return this.valor;
        }

        public bool sosIgual(Comparable x)
        {
            return this.valor == ((Numero)x).getValor();
        }

        public bool sosMayor(Comparable x)
        {
            return this.valor > ((Numero)x).getValor();
        }

        public bool sosMenor(Comparable x)
        {
            return this.valor < ((Numero)x).getValor();
        }
        public override string ToString()
        {
            return string.Format("Número {0}", this.valor);
        }
    }
}
