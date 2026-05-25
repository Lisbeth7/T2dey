using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T2
{
    public class Cola
    {
        private Nodo frente = null;
        private Nodo final = null;

        public void Encolar(Persona p)
        {
            Nodo nuevo = new Nodo(p);

            if (frente == null)
            {
                frente = final = nuevo;
                nuevo.sig = nuevo;
                nuevo.ant = nuevo;
            }
            else
            {
                nuevo.ant = final;
                nuevo.sig = frente;
                final.sig = nuevo;
                frente.ant = nuevo;
                final = nuevo;
            }
        }

        public Persona Desencolar()
        {
            if (frente == null) return null;

            Persona dato = frente.dato;

            if (frente == final)
            {
                frente = final = null;
            }
            else
            {
                Nodo siguiente = frente.sig;
                final.sig = siguiente;
                siguiente.ant = final;
                frente = siguiente;
            }

            return dato;
        }

        public bool EstaVacia()
        {
            return frente == null;
        }

        public void Mostrar()
        {
            if (frente == null) return;

            Nodo aux = frente;
            do
            {
                Console.WriteLine(aux.dato);
                aux = aux.sig;
            } while (aux != frente);
        }
    }
}
