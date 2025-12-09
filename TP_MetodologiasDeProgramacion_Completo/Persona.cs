using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP_MetodologiasDeProgramacion_Completo
{
    internal abstract class Persona : Comparable
    {
        private string nombre;
        private int dni;
        public Persona(string nombre, int dni)
        {
            this.nombre = nombre;
            this.dni = dni;
        }
        public string getNombre()
        {
            return nombre;
        }
        public int getDNI()
        {
            return dni;
        }

        public virtual bool sosIgual(Comparable x)
        {
            return this.dni == ((Persona)x).dni;
        }

        public virtual bool sosMayor(Comparable x)
        {
            return this.dni > ((Persona)x).dni;
        }

        public virtual bool sosMenor(Comparable x)
        {
            return this.dni < ((Persona)x).dni;
        }
    }
}
