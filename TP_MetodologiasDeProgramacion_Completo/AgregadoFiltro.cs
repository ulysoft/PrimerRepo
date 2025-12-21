using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP_MetodologiasDeProgramacion_Completo
{
    internal class AgregadoFiltro : Agregado
    {
        private Agregado coleccionOriginal;
        private Alumno alumnoReferencia;

        public AgregadoFiltro(Agregado coleccion, Alumno referencia)
        {
            this.coleccionOriginal = coleccion;
            this.alumnoReferencia = referencia;
        }

        public Iterador crearIterador()
        {
            Iterador iteradorOriginal = coleccionOriginal.crearIterador();
            return new IteradorPromedio(iteradorOriginal, alumnoReferencia);
        }
    }
}