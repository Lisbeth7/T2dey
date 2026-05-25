using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T2
{
    public class Nodo
    {
        public Persona dato;
        public Nodo sig, ant;
        public Nodo izq, der;

        public Nodo(Persona persona)
        {
            dato = persona;
        }
    }
}
